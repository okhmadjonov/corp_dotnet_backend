using DS.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.PreferredLanguage).HasMaxLength(10);
            builder.HasIndex(x => x.PhoneNumber);
        }
    }
}