namespace MedManager.Application.DTOs.Users
{
    public class PasswordChangeDto
    {
        public required string Password { get; set; }

        public required string ConfirmPassword { get; set; }
    }
}
