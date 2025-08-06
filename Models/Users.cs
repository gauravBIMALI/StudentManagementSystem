using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models
{
    public class Users : IdentityUser
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = null!;
        public DateOnly DOB { get; set; }
        public string? Address { get; internal set; }
    }
}
