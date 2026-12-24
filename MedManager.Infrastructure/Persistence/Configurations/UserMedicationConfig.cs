using MedManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedManager.Infrastructure.Persistence.Configurations
{
    public class UserMedicationConfig : IEntityTypeConfiguration<UserMedication>
    {
        public void Configure(EntityTypeBuilder<UserMedication> builder)
        {
            builder.ToTable("UserMedications");

            builder.HasKey(x => new { x.UserId, x.MedId });

            builder.HasOne(x => x.User)
                .WithMany(g => g.UserMedications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Medication)
                .WithMany(g => g.UserMedications)
                .HasForeignKey(x => x.MedId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
