namespace MedManager.Domain.Entities
{
    public class Medication
    {
        public Guid MedId { get; init; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Amount { get; set; }

        public string QuantityType { get; set; }

        public string ActiveIngredient { get; set; }

        public double DosageMg { get; set; }

        public string? Instructions { get; set; }

        public ICollection<MedicationCategory> MedicationCategories { get; set; } = [];

        public ICollection<UserMedication> UserMedications { get; set; } = [];
    }
}
