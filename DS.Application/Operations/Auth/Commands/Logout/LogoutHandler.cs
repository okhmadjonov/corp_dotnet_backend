using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Auth.Commands.Logout
{
    /// <summary>Joriy sessiyani yopadi. Token bo'lmasa ham xato bermaydi (cookie baribir o'chiriladi).</summary>
    public class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
    {
        private readonly IDSDbContext _db;

        public LogoutHandler(IDSDbContext db) => _db = db;

        public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                var hash = TokenManager.Hash(request.RefreshToken);
                var now = DateTime.UtcNow;
                await _db.RefreshTokens
                    .Where(x => x.TokenHash == hash && x.RevokedAt == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now), cancellationToken);
            }
            return Unit.Value;
        }
    }
}
