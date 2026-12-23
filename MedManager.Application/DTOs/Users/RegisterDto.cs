using System;
using System.Collections.Generic;
using System.Text;

namespace MedManager.Application.DTOs.Users
{
    public class RegisterDto
    {
        public required string Email { get; set; }

        public required string Username { get; set; }

        public required string Password { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
