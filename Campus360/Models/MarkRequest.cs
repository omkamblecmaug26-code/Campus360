using System.ComponentModel.DataAnnotations;

namespace Campus360.Models;

public class MarkRequest
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }
    [Range(1, int.MaxValue)]
    public int SubjectId { get; set; }
    [Required, MaxLength(50)]
    public string ExamType { get; set; } = "";
    [MaxLength(20)]
    public string? Grade { get; set; }
    public decimal MarksGot { get; set; }
    public decimal TotalMarks { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }
}
