using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models
{
    public class Student
    {
        [Key]
        [ForeignKey("User")]
        public int UserId { get; set; }

        public int DepartmentId { get; set; }

        public DateTime AdmissionOn { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        // Navigation properties
        public User User { get; set; } = null!;

        public Department Department { get; set; } = null!;
    }
}