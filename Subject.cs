using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Campus360.Models
{
    [Index(nameof(SubjectCode), IsUnique = true)]
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Subject name is required")]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject code is required")]
        [StringLength(20)]
        public string SubjectCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Select a department")]
        public int DepartmentId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; } = null!;
    }
}
