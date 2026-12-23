namespace MedManager.Application.DTOs.Medications
{
    public class CreateMedDto
    {
        public required string MedName { get; set; }

        public string? Description { get; set; }

        public int Amount { get; set; }

        public required string QuantityType { get; set; }

        public required string ActiveIngredient { get; set; }

        public double DosageMg { get; set; }

        public string? Instructions { get; set; }
    }
}
