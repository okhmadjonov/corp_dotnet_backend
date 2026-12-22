using DS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Orders.Common
{
    public static class OrderProducts
    {
        /// <summary>Buyurtma qatorlari uchun slug va rasm (o'chirilgan lekalolar ham)</summary>
        public static async Task<Dictionary<Guid, (string Slug, string? Thumb)>> LoadAsync(IDSDbContext db, IEnumerable<Guid> productIds, CancellationToken ct)
        {
            var ids = productIds.Distinct().ToList();
            var rows = await db.Products.IgnoreQueryFilters().AsNoTracking()
                .Where(p => ids.Contains(p.Id))
                .Select(p => new
                {
                    p.Id, p.Slug,
                    Thumb = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ThumbnailPath ?? i.Path).FirstOrDefault(),
                })
                .ToListAsync(ct);
            return rows.ToDictionary(r => r.Id, r => (r.Slug, r.Thumb));
        }
    }
}
