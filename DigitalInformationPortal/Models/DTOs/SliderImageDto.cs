using System.ComponentModel.DataAnnotations;
using System.Web;

namespace DigitalInformationPortal.Models.DTOs
{
    public class SliderImageDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Caption is required")]
        [StringLength(200)]
        public string Caption { get; set; }

        [Display(Name = "Display Order")]
        [Range(0, 999, ErrorMessage = "Order must be between 0 and 999")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Show on home page")]
        public bool IsActive { get; set; }

        public string ExistingImagePath { get; set; }

        [Display(Name = "Image")]
        public HttpPostedFileBase ImageFile { get; set; }
    }
}