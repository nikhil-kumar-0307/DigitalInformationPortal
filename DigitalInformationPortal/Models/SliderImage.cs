using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalInformationPortal.Models
{
    [Table("SliderImages")]
    public class SliderImage
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Caption { get; set; }

        [Required, StringLength(300)]
        public string ImagePath { get; set; }      // e.g. ~/Content/uploads/slider/abc.jpg

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }

        public DateTime UploadedOn { get; set; }
    }
}