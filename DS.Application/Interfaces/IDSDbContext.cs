using Microsoft.AspNetCore.Identity;
using DS.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace DS.Application.Interfaces
{
    public interface IDSDbContext
    {
        DbSet<User> Users { get; set; }
        DbSet<Role> Roles { get; set; }
        DbSet<IdentityUserRole<Guid>> UserRoles { get; set; }
        DbSet<RefreshToken> RefreshTokens { get; set; }

        DbSet<Language> Languages { get; set; }
        DbSet<Gender> Genders { get; set; }
        DbSet<GenderTranslate> GenderTranslates { get; set; }
        DbSet<Season> Seasons { get; set; }
        DbSet<SeasonTranslate> SeasonTranslates { get; set; }
        DbSet<AgeCategory> AgeCategories { get; set; }
        DbSet<AgeCategoryTranslate> AgeCategoryTranslates { get; set; }
        DbSet<ClothingType> ClothingTypes { get; set; }
        DbSet<ClothingTypeTranslate> ClothingTypeTranslates { get; set; }

        DbSet<Product> Products { get; set; }
        DbSet<ProductTranslate> ProductTranslates { get; set; }
        DbSet<ProductImage> ProductImages { get; set; }
        DbSet<ProductFile> ProductFiles { get; set; }

        DbSet<Favorite> Favorites { get; set; }
        DbSet<CartItem> CartItems { get; set; }
        DbSet<Order> Orders { get; set; }
        DbSet<OrderItem> OrderItems { get; set; }
        DbSet<Purchase> Purchases { get; set; }

        DatabaseFacade Database { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}