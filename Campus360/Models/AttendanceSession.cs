
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models
{
    public class AttendanceSession
    {
        [Key]
        public int AttendanceSessionId { get; set; }

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        [Required]
        public int FacultyId { get; set; }

        [Required]
        [StringLength(200)]
        public string QRToken { get; set; } = string.Empty;

        public DateTime ExpireAt { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        // Navigation properties
        [ForeignKey("FacultyId")]
        public Faculty Faculty { get; set; } = null!;

        public ICollection<Attendance> Attendances { get; set; }
            = new List<Attendance>();
    }
}
