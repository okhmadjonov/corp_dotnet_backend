using DS.Domain.Models.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DS.Persistence.Extensions
{
    public static class ModelBuilderExtensions
    {
        // ISoftDeletable bo'lgan har bir jadvalga: WHERE is_deleted = false
        public static void ApplySoftDeleteFilter(this ModelBuilder builder)
        {
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (!typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType) || entityType.BaseType != null)
                    continue;

                var parameter = Expression.Parameter(entityType.ClrType, "x");
                var body = Expression.Not(Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted)));
                builder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(body, parameter));
            }
        }
    }
}