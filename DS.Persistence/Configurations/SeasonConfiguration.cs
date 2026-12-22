using DS.Domain.Models;
using DS.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Persistence.Configurations
{
    public class SeasonConfiguration : IEntityTypeConfiguration<Season>
    {
        public void Configure(EntityTypeBuilder<Season> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Key).HasMaxLength(50).IsRequired();
            builder.HasIndex(x => x.Key).IsUnique();
        }
    }

    public class SeasonTranslateConfiguration : TranslationConfiguration<SeasonTranslate>
    {
        public override void Configure(EntityTypeBuilder<SeasonTranslate> builder)
        {
            base.Configure(builder);
            builder.HasOne(x => x.Season).WithMany(x => x.Translations).HasForeignKey(x => x.SeasonId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.SeasonId, x.LanguageId }).IsUnique();
        }
    }
}