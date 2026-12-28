
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int AttendanceSessionId { get; set; }

        [Required]
        public int StudentId { get; set; }

        public DateTime MarkedAt { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Present";

        // Navigation properties
        [ForeignKey("AttendanceSessionId")]
        public AttendanceSession AttendanceSession { get; set; }
            = null!;

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;
    }
}
