using DS.Domain.Constants;
using DS.Domain.Models;

namespace DS.Application.Operations.Auth.Common
{
    public class CurrentUserVm
    {
        public Guid Id { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; }
        public string? PreferredLanguage { get; set; }
        public DateTime CreatedAt { get; set; }

        public static CurrentUserVm From(User user, IList<string> roles) => new()
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber ?? user.UserName ?? string.Empty,
            FullName = user.FullName,
            Role = DS.Domain.Constants.Roles.Primary(roles),
            Roles = roles.ToList(),
            IsActive = user.IsActive,
            PreferredLanguage = user.PreferredLanguage,
            CreatedAt = user.CreatedAt,
        };
    }
}
