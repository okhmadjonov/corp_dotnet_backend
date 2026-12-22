using DS.Application.Common.Models;
using DS.Application.Interfaces;
using MediatR;

namespace DS.Application.Operations.Admin.Users
{
    public class AdminUserVm
    {
        public Guid Id { get; set; }
        public string? PhoneNumber { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? PreferredLanguage { get; set; }
        public int OrdersCount { get; set; }
        public int PurchasesCount { get; set; }
        /// <summary>Oxirgi kirish (sessiya ochilgan vaqt)</summary>
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class GetAdminUsersQuery : PageQuery, IRequest<PagedResult<AdminUserVm>>
    {
        /// <summary>Telefon yoki ism</summary>
        public string? Search { get; set; }
        /// <summary>SuperAdmin | Operator | Customer</summary>
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }

    public record GetAdminUserQuery(Guid Id) : IRequest<AdminUserVm>;

    /// <summary>SuperAdmin: yangi foydalanuvchi (xodim yoki xaridor)</summary>
    public class CreateUserCommand : IRequest<AdminUserVm>, ISensitiveRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    /// <summary>SuperAdmin: ism, rol, bloklash. O'zini bloklash yoki rolini o'zgartirish mumkin emas.</summary>
    public class UpdateUserCommand : IRequest<AdminUserVm>
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class UpdateUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public UpdateUserCommand ToCommand(Guid id) => new() { Id = id, FullName = FullName, Role = Role, IsActive = IsActive };
    }

    /// <summary>SuperAdmin: parolni tiklash (barcha sessiyalar yopiladi)</summary>
    public class ResetUserPasswordCommand : IRequest<Unit>, ISensitiveRequest
    {
        public Guid Id { get; set; }
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ResetUserPasswordDto
    {
        public string NewPassword { get; set; } = string.Empty;
    }
}
