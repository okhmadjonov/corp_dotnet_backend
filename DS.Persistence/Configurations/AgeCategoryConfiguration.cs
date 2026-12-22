using DS.Domain.Models;
using DS.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Persistence.Configurations
{
    public class AgeCategoryConfiguration : DefaultTableConfiguration<AgeCategory>
    {
        public override void Configure(EntityTypeBuilder<AgeCategory> builder)
        {
            base.Configure(builder);
            builder.HasOne(x => x.Gender).WithMany(x => x.AgeCategories).HasForeignKey(x => x.GenderId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.GenderId, x.SortOrder });
        }
    }

    public class AgeCategoryTranslateConfiguration : TranslationConfiguration<AgeCategoryTranslate>
    {
        public override void Configure(EntityTypeBuilder<AgeCategoryTranslate> builder)
        {
            base.Configure(builder);
            builder.HasOne(x => x.AgeCategory).WithMany(x => x.Translations).HasForeignKey(x => x.AgeCategoryId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.AgeCategoryId, x.LanguageId }).IsUnique();
        }
    }
}