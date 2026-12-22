using Microsoft.AspNetCore.Identity;

namespace DS.Domain.Models
{
    public class Role : IdentityRole<Guid>
    {
        public string? Description { get; set; }
    }
}