using DS.Domain.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace DS.Domain.Models
{
    public class User : IdentityUser<Guid>, IAuditable, ISoftDeletable
    {
        public string FullName { get; set; } = string.Empty;
        public string? PreferredLanguage { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}