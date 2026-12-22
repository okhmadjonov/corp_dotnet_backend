using DS.Domain.Models;
using DS.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Persistence.Configurations
{
    public class ProductConfiguration : DefaultTableConfiguration<Product>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.Slug).HasMaxLength(250).IsRequired();
            builder.Property(x => x.Price).HasPrecision(12, 2);
            builder.Property(x => x.SizeRange).HasMaxLength(50);

            builder.HasIndex(x => x.Slug).IsUnique().HasFilter("is_deleted = false");
            builder.HasIndex(x => x.AgeCategoryId);
            builder.HasIndex(x => x.ClothingTypeId);

            builder.HasOne(x => x.AgeCategory).WithMany().HasForeignKey(x => x.AgeCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ClothingType).WithMany().HasForeignKey(x => x.ClothingTypeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Seasons).WithMany().UsingEntity<Dictionary<string, object>>(
                "product_seasons",
                r => r.HasOne<Season>().WithMany().HasForeignKey("season_id").OnDelete(DeleteBehavior.Restrict),
                l => l.HasOne<Product>().WithMany().HasForeignKey("product_id").OnDelete(DeleteBehavior.Cascade));
        }
    }

    public class ProductTranslateConfiguration : TranslationConfiguration<ProductTranslate>
    {
        public override void Configure(EntityTypeBuilder<ProductTranslate> builder)
        {
            base.Configure(builder);
            builder.HasOne(x => x.Product).WithMany(x => x.Translations).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.ProductId, x.LanguageId }).IsUnique();
        }
    }

    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Path).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ThumbnailPath).HasMaxLength(500);
            builder.HasOne(x => x.Product).WithMany(x => x.Images).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class ProductFileConfiguration : IEntityTypeConfiguration<ProductFile>
    {
        public void Configure(EntityTypeBuilder<ProductFile> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.StoredName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.OriginalName).HasMaxLength(255).IsRequired();
            builder.Property(x => x.FileType).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
            builder.HasOne(x => x.Product).WithMany(x => x.Files).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}