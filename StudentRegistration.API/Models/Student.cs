using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.API.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        public string StudentId { get; set; } = default!;
        [Required]
        public string FirstName { get; set; } = default!;
        [Required]
        public string LastName { get; set; } = default!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
        [Phone]
        public string? PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Status { get; set; } = "Active"; // Active, Inactive, Graduated, Suspended
        [Required]
        public int DepartmentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property (will be populated by service)
        public Department? Department { get; set; }

        // Computed property for display
        public string FullName => $"{FirstName} {LastName}";
    }
}