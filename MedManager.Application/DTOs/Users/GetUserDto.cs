using MedManager.Domain.Entities;

namespace MedManager.Application.DTOs.Users
{
    public class GetUserDto
    {
        public Guid UserId { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public DateTime Created { get; set; }

        public DateTime? LastUpdated { get; set; }

        public string? PhoneNumber { get; set; }

        public List<UserMedication>? Medications { get; set; }

        public List<UserCategory>? Categories { get; set; }
    }
}
