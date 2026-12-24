using MedManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedManager.Infrastructure.Persistence.Configurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(g => g.CategoryId);

            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.IsPrivate)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(g => g.Description)
                .HasMaxLength(500);

            builder.HasOne(g => g.ParentCategory)
            .WithMany(g => g.ChildCategories)
            .HasForeignKey(g => g.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
