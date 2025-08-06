using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModel
{
    public class RegisterViewModel
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateOnly DOB { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public int StudentId { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = null!;
        public string? Role { get; set; } // Optional, can be used to assign roles like "Student", "Teacher", etc.w
    }
}
