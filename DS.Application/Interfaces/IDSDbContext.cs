using Microsoft.EntityFrameworkCore.Infrastructure;

namespace DS.Application.Interfaces
{
    public interface IDSDbContext
    {
        // DbSet'lar Domain modellari tayyor bo'lgach qo'shiladi

        public DatabaseFacade Database { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
