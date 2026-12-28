
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models
{
    public class Faculty
    {
        [Key]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100)]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "Designation is required")]
        [StringLength(100)]
        public string Designation { get; set; }

        // Navigation properties

        public User User { get; set; }

        public Department Department { get; set; }
    }
}
