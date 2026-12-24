using MedManager.Domain.Entities;
//using MedManager.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace MedManager.Infrastructure.Persistence
{
    public class MedManagerDbContext(DbContextOptions<MedManagerDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        public DbSet<Medication> Medication => Set<Medication>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<MedicationCategory> MedicationCategories => Set<MedicationCategory>();

        public DbSet<UserCategory> UserCategories => Set<UserCategory>();

        public DbSet<UserMedication> UserMedications => Set<UserMedication>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedManagerDbContext).Assembly);
            //SeedData.Apply(modelBuilder);
        }
    }
}
