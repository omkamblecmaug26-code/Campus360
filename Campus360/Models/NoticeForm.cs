using System.ComponentModel.DataAnnotations;

namespace Campus360.Models
{
    public class NoticeForm
    {
        public int NoticeId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        public int CreatedByUserId { get; set; }
    }
}