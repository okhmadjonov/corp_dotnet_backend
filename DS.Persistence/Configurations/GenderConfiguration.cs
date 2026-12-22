using DS.Domain.Models;
using DS.Persistence.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Persistence.Configurations
{
    public class GenderConfiguration : IEntityTypeConfiguration<Gender>
    {
        public void Configure(EntityTypeBuilder<Gender> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Key).HasMaxLength(50).IsRequired();
            builder.HasIndex(x => x.Key).IsUnique();
        }
    }

    public class GenderTranslateConfiguration : TranslationConfiguration<GenderTranslate>
    {
        public override void Configure(EntityTypeBuilder<GenderTranslate> builder)
        {
            base.Configure(builder);
            builder.HasOne(x => x.Gender).WithMany(x => x.Translations).HasForeignKey(x => x.GenderId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.GenderId, x.LanguageId }).IsUnique();
        }
    }
}