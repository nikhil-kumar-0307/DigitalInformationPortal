using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalInformationPortal.Models
{
    [Table("LatestUpdates")]
    public class LatestUpdate
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(250)]
        public string Title { get; set; }

        [StringLength(500)]
        public string LinkUrl { get; set; }

        [Required, StringLength(20)]
        public string Badge { get; set; }          // NEW / INFO / NOTICE

        public DateTime PostedOn { get; set; }

        public bool IsActive { get; set; }
    }
}