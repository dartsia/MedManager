using MedManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedManager.Infrastructure.Persistence.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(g => g.UserId);

            builder.Property(g => g.Username)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(g => g.Email).IsUnique();

            builder.Property(g => g.PhoneNumber)
                .HasMaxLength(50);

            builder.HasIndex(g => g.PhoneNumber).IsUnique();
        }
    }
}
