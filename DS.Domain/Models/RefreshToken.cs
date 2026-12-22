using DS.Domain.Enums;
using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class RefreshToken : EmptyTable
    {
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public string TokenHash { get; set; } = string.Empty;
        public ClientApp App { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RotatedAt { get; set; }     // yangisiga almashtirilgan vaqt
        public DateTime? RevokedAt { get; set; }     // logout yoki o'g'irlik aniqlangan vaqt

        public string? Ip { get; set; }
        public string? UserAgent { get; set; }

        public bool IsActive(DateTime utcNow) =>
            RevokedAt == null && RotatedAt == null && ExpiresAt > utcNow;
    }
}