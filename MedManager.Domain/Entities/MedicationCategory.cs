namespace MedManager.Domain.Entities
{
    public class MedicationCategory
    {
        public Guid MedId { get; set; }

        public Guid CategoryId { get; set; }

        public Medication Medication { get; set; }

        public Category Category { get; set; }
    }
}
