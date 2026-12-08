using System.ComponentModel.DataAnnotations;

namespace DigitalInformationPortal.Models.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Employee ID is required")]
        [Display(Name = "Username / Emp-Code")]
        public string EmpCode { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}