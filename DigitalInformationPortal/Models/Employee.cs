using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalInformationPortal.Models
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Index("IX_Employee_EmpCode", IsUnique = true)]
        public string EmpCode { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Password { get; set; }   // plain text ONLY for dummy data

        [Required]
        [StringLength(20)]
        public string Role { get; set; }       // "Admin" or "Employee"

        [StringLength(100)]
        public string Department { get; set; }
    }
}