using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalInformationPortal.Models
{
    [Table("CategoryItems")]
    public class CategoryItem
    {
        [Key]
        public int Id { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [Required, StringLength(250)]
        public string Title { get; set; }

        [Required, StringLength(20)]
        public string ItemType { get; set; }       // "Document" or "Link"

        [StringLength(300)]
        public string FilePath { get; set; }       // ~/Content/uploads/docs/xxxx.pdf

        [StringLength(250)]
        public string FileName { get; set; }       // original name, for display

        [StringLength(500)]
        public string LinkUrl { get; set; }

        public DateTime PostedOn { get; set; }

        public bool IsActive { get; set; }
    }
}