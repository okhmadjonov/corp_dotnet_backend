using DS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DS.Persistence
{
    // Identity bosqichida: IdentityDbContext<User, Role, Guid> ga o'tadi
    public class DSDbContext : DbContext, IDSDbContext
    {
        public DSDbContext(DbContextOptions<DSDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
