using System.ComponentModel.DataAnnotations;

namespace DigitalInformationPortal.Models.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Section name is required")]
        [StringLength(100)]
        [Display(Name = "Section Name")]
        public string Name { get; set; }

        public string Icon { get; set; }

        [Required(ErrorMessage = "Please select a colour")]
        public string Color { get; set; }

        [Display(Name = "Display Order")]
        [Range(0, 999, ErrorMessage = "Order must be between 0 and 999")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Show on home page")]
        public bool IsActive { get; set; }
    }
}