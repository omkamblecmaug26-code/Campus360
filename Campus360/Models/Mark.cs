using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Models;

[Table("Marks")]
[Index(nameof(StudentId), nameof(SubjectId), nameof(ExamType), IsUnique = true)]
public class Mark
{
    [Key]
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    [Required, MaxLength(50)]
    public string ExamType { get; set; } = "";
    [MaxLength(20)]
    public string? Grade { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal MarksGot { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalMarks { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }
}
