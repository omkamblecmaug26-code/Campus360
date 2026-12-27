using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models
{
    public class Notice
    {
        [Key]
        public int NoticeId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        [ForeignKey("CreatedBy")]
        public int CreatedByUserId { get; set; }

        public DateTime CreatedOn { get; set; }

        // Navigation property
        public User CreatedBy { get; set; }
    }
}