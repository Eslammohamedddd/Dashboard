using System.ComponentModel.DataAnnotations;

namespace Dashboard.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [MaxLength(30, ErrorMessage = "Name must be less than 30 characters")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [RegularExpression(
            @"^[a-zA-Z0-9._%+-]+@gmail\.com$",
            ErrorMessage = "Please enter a valid Gmail address."
        )]
        public string Email { get; set; }


        [Required(ErrorMessage = "Address is required")]
        [MinLength(3)]
        [MaxLength(30)]
        public string Address { get; set; }


        [Required(ErrorMessage = "National ID is required")]
        [RegularExpression(
            @"^\d{14}$",
            ErrorMessage = "National ID must be exactly 14 digits"
        )]
        public string NationalId { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}