using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalInformationPortal.Models
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(10)]
        public string Icon { get; set; }           // emoji shown on the home card

        [Required, StringLength(20)]
        public string Color { get; set; }          // blue / green / orange / red / navy

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<CategoryItem> Items { get; set; }
    }
}