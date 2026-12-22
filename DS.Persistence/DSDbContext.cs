using DS.Application.Interfaces;
using DS.Domain.Models;
using DS.Domain.Models.Base;
using DS.Persistence.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DS.Persistence
{
    public class DSDbContext : IdentityDbContext<User, Role, Guid>, IDSDbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public DSDbContext(DbContextOptions<DSDbContext> options, ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<Language> Languages { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<GenderTranslate> GenderTranslates { get; set; }
        public DbSet<Season> Seasons { get; set; }
        public DbSet<SeasonTranslate> SeasonTranslates { get; set; }
        public DbSet<AgeCategory> AgeCategories { get; set; }
        public DbSet<AgeCategoryTranslate> AgeCategoryTranslates { get; set; }
        public DbSet<ClothingType> ClothingTypes { get; set; }
        public DbSet<ClothingTypeTranslate> ClothingTypeTranslates { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductTranslate> ProductTranslates { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductFile> ProductFiles { get; set; }

        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Purchase> Purchases { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Identity jadvallari: AspNetUsers -> users va hokazo
            builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");

            builder.HasSequence<long>("order_numbers").StartsAt(1001);

            builder.ApplyConfigurationsFromAssembly(typeof(DSDbContext).Assembly);
            builder.ApplySoftDeleteFilter();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAudit();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAudit()
        {
            var now = DateTime.UtcNow;
            Guid? userId = _currentUserService.UserId == Guid.Empty ? null : _currentUserService.UserId;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Metadata.FindProperty("CreatedAt") != null)
                        entry.Property("CreatedAt").CurrentValue = now;

                    if (entry.Entity is DefaultTable created)
                        created.CreatedById ??= userId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    if (entry.Metadata.FindProperty("UpdatedAt") != null)
                        entry.Property("UpdatedAt").CurrentValue = now;

                    if (entry.Entity is DefaultTable updated)
                        updated.UpdatedById = userId;

                    // IsDeleted false -> true bo'lsa: kim va qachon o'chirgani
                    if (entry.Entity is ISoftDeletable deleted
                        && deleted.IsDeleted
                        && entry.Property(nameof(ISoftDeletable.IsDeleted)).OriginalValue is false)
                    {
                        deleted.DeletedAt = now;
                        if (entry.Entity is DefaultTable d)
                            d.DeletedById = userId;
                    }
                }
            }
        }
    }
}