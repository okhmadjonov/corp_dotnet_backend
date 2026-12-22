using DS.Domain.Models;
using DS.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Persistence.Configurations
{
    public class ClothingTypeConfiguration : DefaultTableConfiguration<ClothingType>
    {
        public override void Configure(EntityTypeBuilder<ClothingType> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.Slug).HasMaxLength(100).IsRequired();
            builder.HasIndex(x => x.Slug).IsUnique().HasFilter("is_deleted = false");
        }
    }

    public class ClothingTypeTranslateConfiguration : TranslationConfiguration<ClothingTypeTranslate>
    {
        public override void Configure(EntityTypeBuilder<ClothingTypeTranslate> builder)
        {
            base.Configure(builder);
            builder.HasOne(x => x.ClothingType).WithMany(x => x.Translations).HasForeignKey(x => x.ClothingTypeId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.ClothingTypeId, x.LanguageId }).IsUnique();
        }
    }
}