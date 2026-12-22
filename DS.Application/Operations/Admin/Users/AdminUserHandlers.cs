using DS.Application.Common.Exceptions;
using DS.Application.Common.Models;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Constants;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Admin.Users
{
    public class AdminUserHandlers :
        IRequestHandler<GetAdminUsersQuery, PagedResult<AdminUserVm>>,
        IRequestHandler<GetAdminUserQuery, AdminUserVm>,
        IRequestHandler<CreateUserCommand, AdminUserVm>,
        IRequestHandler<UpdateUserCommand, AdminUserVm>,
        IRequestHandler<ResetUserPasswordCommand, Unit>
    {
        private readonly IDSDbContext _db;
        private readonly UserManager<User> _users;
        private readonly ICurrentUserService _current;
        private readonly AuthSessionService _sessions;

        public AdminUserHandlers(IDSDbContext db, UserManager<User> users, ICurrentUserService current, AuthSessionService sessions)
        {
            _db = db;
            _users = users;
            _current = current;
            _sessions = sessions;
        }

        public async Task<PagedResult<AdminUserVm>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken)
        {
            var query = _db.Users.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().TrimStart('+').ToLower();
                query = query.Where(u => u.PhoneNumber!.Contains(term) || u.FullName.ToLower().Contains(term));
            }
            if (request.IsActive is { } active) query = query.Where(u => u.IsActive == active);
            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                var roleId = await _db.Roles.Where(r => r.Name == request.Role).Select(r => (Guid?)r.Id).FirstOrDefaultAsync(cancellationToken);
                if (roleId == null) return new PagedResult<AdminUserVm>(new(), 0, request.SafePage, request.SafeSize);
                query = query.Where(u => _db.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == roleId));
            }

            var total = await query.CountAsync(cancellationToken);
            var page = await query.OrderByDescending(u => u.CreatedAt).Skip(request.Skip).Take(request.SafeSize).ToListAsync(cancellationToken);
            return new PagedResult<AdminUserVm>(await ToVmsAsync(page, cancellationToken), total, request.SafePage, request.SafeSize);
        }

        public async Task<AdminUserVm> Handle(GetAdminUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Foydalanuvchi", request.Id);
            return (await ToVmsAsync(new List<User> { user }, cancellationToken)).Single();
        }

        public async Task<AdminUserVm> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var phone = PhoneNumber.Normalize(request.PhoneNumber);
            if (await _users.FindByNameAsync(phone) != null)
                throw new ConflictException("Bu telefon raqam bilan akkaunt bor");

            var user = new User
            {
                UserName = phone,
                PhoneNumber = phone,
                PhoneNumberConfirmed = true,
                FullName = request.FullName.Trim(),
                IsActive = true,
            };
            Ensure(await _users.CreateAsync(user, request.Password));
            Ensure(await _users.AddToRoleAsync(user, request.Role));
            return await Handle(new GetAdminUserQuery(user.Id), cancellationToken);
        }

        public async Task<AdminUserVm> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Foydalanuvchi", request.Id);
            var roles = await _users.GetRolesAsync(user);
            var currentRole = Roles.Primary(roles);
            var isSelf = user.Id == _current.UserId;

            if (isSelf && request.Role != currentRole)
                throw new ForbiddenException("O'z rolingizni o'zgartira olmaysiz");
            if (isSelf && !request.IsActive)
                throw new ForbiddenException("O'zingizni bloklay olmaysiz");

            user.FullName = request.FullName.Trim();
            var blockNow = user.IsActive && !request.IsActive;
            user.IsActive = request.IsActive;
            Ensure(await _users.UpdateAsync(user));

            if (request.Role != currentRole || roles.Count != 1)
            {
                Ensure(await _users.RemoveFromRolesAsync(user, roles));
                Ensure(await _users.AddToRoleAsync(user, request.Role));
            }

            // bloklangan yoki huquqi o'zgargan foydalanuvchi qayta kirsin
            if (blockNow || request.Role != currentRole)
                await _sessions.RevokeAllAsync(user.Id, cancellationToken);

            return await Handle(new GetAdminUserQuery(user.Id), cancellationToken);
        }

        public async Task<Unit> Handle(ResetUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Foydalanuvchi", request.Id);

            // token provider kerak emas: parol qoidalari tekshiriladi va hash to'g'ridan-to'g'ri yoziladi
            foreach (var validator in _users.PasswordValidators)
                Ensure(await validator.ValidateAsync(_users, user, request.NewPassword));
            user.PasswordHash = _users.PasswordHasher.HashPassword(user, request.NewPassword);
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;
            Ensure(await _users.UpdateSecurityStampAsync(user));
            await _sessions.RevokeAllAsync(user.Id, cancellationToken);
            return Unit.Value;
        }

        private async Task<List<AdminUserVm>> ToVmsAsync(List<User> users, CancellationToken ct)
        {
            var ids = users.Select(u => u.Id).ToList();
            var roles = await _db.UserRoles.Where(ur => ids.Contains(ur.UserId))
                .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
                .ToListAsync(ct);
            var orders = await _db.Orders.Where(o => ids.Contains(o.UserId)).GroupBy(o => o.UserId)
                .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);
            var purchases = await _db.Purchases.Where(p => ids.Contains(p.UserId)).GroupBy(p => p.UserId)
                .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);
            var logins = await _db.RefreshTokens.Where(t => ids.Contains(t.UserId)).GroupBy(t => t.UserId)
                .Select(g => new { g.Key, Last = g.Max(t => t.CreatedAt) }).ToDictionaryAsync(x => x.Key, x => x.Last, ct);

            return users.Select(u => new AdminUserVm
            {
                Id = u.Id,
                PhoneNumber = u.PhoneNumber,
                FullName = u.FullName,
                Role = Roles.Primary(roles.Where(r => r.UserId == u.Id).Select(r => r.Name!)),
                IsActive = u.IsActive,
                PreferredLanguage = u.PreferredLanguage,
                OrdersCount = orders.GetValueOrDefault(u.Id),
                PurchasesCount = purchases.GetValueOrDefault(u.Id),
                LastLoginAt = logins.TryGetValue(u.Id, out var last) ? last : null,
                CreatedAt = u.CreatedAt,
            }).ToList();
        }

        private static void Ensure(IdentityResult result)
        {
            if (!result.Succeeded)
                throw new BadRequestException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
