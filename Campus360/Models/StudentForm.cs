using System.ComponentModel.DataAnnotations;

namespace Campus360.Models
{
    public class StudentForm
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a department")]
        public int DepartmentId { get; set; }

        [DataType(DataType.Date)]
        public DateTime AdmissionOn { get; set; } = DateTime.Today;

        [Required]
        public string Status { get; set; } = "Active";
    }
}