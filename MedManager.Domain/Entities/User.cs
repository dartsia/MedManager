namespace MedManager.Domain.Entities
{
    public class User
    {
        public Guid UserId { get; init; }

        public string Username {  get; set; } = string.Empty;

        public string HashPassword { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime Created { get; set; } = DateTime.Now;

        public DateTime? LastUpdated { get; set; }

        public string? PhoneNumber { get; set; }

        public ICollection<UserCategory> UserCategories { get; set; } = [];

        public ICollection<UserMedication> UserMedications { get; set; } = [];
    }
}
