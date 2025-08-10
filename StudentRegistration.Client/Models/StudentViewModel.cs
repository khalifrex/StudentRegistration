using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Client.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [DisplayName("Student ID")]
        public string StudentId { get; set; } = default!;
        
        [Required]
        [DisplayName("First Name")]
        public string FirstName { get; set; } = default!;
        
        [Required]
        [DisplayName("Last Name")]
        public string LastName { get; set; } = default!;
        
        [Required]
        [EmailAddress]
        [DisplayName("Email Address")]
        public string Email { get; set; } = default!;
        
        [Phone]
        [DisplayName("Phone Number")]
        public string? PhoneNumber { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        [DisplayName("Date of Birth")]
        public DateTime DateOfBirth { get; set; }
        
        [Required]
        public string Status { get; set; } = "Active";
        
        [Required]
        [DisplayName("Department")]
        public int DepartmentId { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        // Navigation property for display
        public DepartmentViewModel? Department { get; set; }
        
        // Computed property for display
        public string FullName => $"{FirstName} {LastName}";
        
        // Computed property for age
        public int Age => DateTime.Now.Year - DateOfBirth.Year - (DateTime.Now.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);
    }
}