using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [MinLength(2, ErrorMessage = "Department name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Department name must be less than 50 characters")]
        public string DeptName { get; set; }

        // Navigation Property
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}