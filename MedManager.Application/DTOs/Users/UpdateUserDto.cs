namespace MedManager.Application.DTOs.Users
{
    public class UpdateUserDto
    {
        public required Guid UserId { get; set; }

        public string? UserName { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
