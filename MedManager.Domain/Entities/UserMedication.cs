namespace MedManager.Domain.Entities
{
    public class UserMedication
    {
        public Guid UserId { get; set; }

        public Guid MedId { get; set; }

        public bool IsFavourite { get; set; }

        public User User { get; set; }

        public Medication Medication { get; set; }
    }
}
