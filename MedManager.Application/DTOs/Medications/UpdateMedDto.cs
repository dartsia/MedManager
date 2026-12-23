namespace MedManager.Application.DTOs.Medications
{
    public class UpdateMedDto
    {
        public required Guid MedId { get; set; }

        public string? MedName { get; set; }

        public string? Description { get; set; }

        public int? Amount { get; set; }

        public string? QuantityType { get; set; }

        public string? ActiveIngredient { get; set; }

        public double? DosageMg { get; set; }

        public string? Instructions { get; set; }

        public List<MedicationCategory>? MedicationCategories { get; set; }
    }
}
