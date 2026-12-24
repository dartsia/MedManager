using MedManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedManager.Infrastructure.Persistence.Configurations
{
    internal class MedicationCategoryConfig : IEntityTypeConfiguration<MedicationCategory>
    {
        public void Configure(EntityTypeBuilder<MedicationCategory> builder)
        {
            builder.ToTable("MedicationCategories");

            builder.HasKey(x => new { x.CategoryId, x.MedId });

            builder.HasOne(x => x.Category)
                .WithMany(g => g.MedicationCategories)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Medication)
                .WithMany(g => g.MedicationCategories)
                .HasForeignKey(x => x.MedId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
