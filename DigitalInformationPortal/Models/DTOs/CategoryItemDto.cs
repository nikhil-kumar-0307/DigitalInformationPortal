using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace DigitalInformationPortal.Models.DTOs
{
    public class CategoryItemDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(250)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please select a type")]
        [Display(Name = "Type")]
        public string ItemType { get; set; }

        [Display(Name = "Link URL")]
        [StringLength(500)]
        public string LinkUrl { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [Display(Name = "Posted On")]
        public DateTime PostedOn { get; set; }

        [Display(Name = "Show on home page")]
        public bool IsActive { get; set; }

        public string ExistingFilePath { get; set; }
        public string ExistingFileName { get; set; }

        [Display(Name = "Document")]
        public HttpPostedFileBase DocFile { get; set; }
    }
}