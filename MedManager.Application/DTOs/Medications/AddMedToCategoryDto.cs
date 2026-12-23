namespace MedManager.Application.DTOs.Medications
{
    public class AddMedToCategoryDto
    {
        public Guid MedId { get; set; }

        public Guid CategoryId { get; set; }
    }
}
