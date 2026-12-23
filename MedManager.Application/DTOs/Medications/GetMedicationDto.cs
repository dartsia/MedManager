using MedManager.Domain.Entities;

namespace MedManager.Application.DTOs.Medications
{
    public class GetMedicationDto
    {
        public Guid MedId { get; set; }

        public string MedName { get; set; }

        public string? Description { get; set; }

        public int Amount { get; set; }

        public string QuantityType { get; set; }

        public string ActiveIngredient { get; set; }

        public double DosageMg { get; set; }

        public string? Instructions { get; set; }

        public List<MedicationCategory>? MedicationCategories { get; set; }
    }
}
