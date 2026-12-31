using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace Campus360.Models
{
    
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Minimum 3 to Maximum 100 characters required.")]
        public string DepartmentName { get; set; } = string.Empty;

        [MaxLength(300,ErrorMessage = "Exceeding maximum length of character.")]
        public string? Description { get; set; }
    }
}
