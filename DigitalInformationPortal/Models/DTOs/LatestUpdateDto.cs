using System;
using System.ComponentModel.DataAnnotations;

namespace DigitalInformationPortal.Models.DTOs
{
    public class LatestUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(250)]
        public string Title { get; set; }

        [Display(Name = "Link (optional)")]
        [StringLength(500)]
        public string LinkUrl { get; set; }

        [Required(ErrorMessage = "Please select a badge")]
        public string Badge { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [Display(Name = "Posted On")]
        public DateTime PostedOn { get; set; }

        [Display(Name = "Show on home page")]
        public bool IsActive { get; set; }
    }
}