using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [MaxLength(50, ErrorMessage = "Name must be less than 50 characters")]
        public string EmpName { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Range(1000, 100000, ErrorMessage = "Salary must be between 1,000 and 100,000")]
        public int Salary { get; set; }

        [Required(ErrorMessage = "Created date is required")]
        public DateTime CreatedDate { get; set; }

        [Required(ErrorMessage = "Job title is required")]
        [MinLength(2, ErrorMessage = "Job title must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Job title must be less than 50 characters")]
        public string JobTitle { get; set; }

        public int Departmentid { get; set; }
        

        public Department? Department { get; set; }
    }
}
