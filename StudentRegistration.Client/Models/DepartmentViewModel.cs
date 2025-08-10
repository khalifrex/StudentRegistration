using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Client.Models
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [DisplayName("Department Name")]
        public string DepartmentName { get; set; } = default!;
        
        [DisplayName("Description")]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public int StudentCount { get; set; }
    }
}
