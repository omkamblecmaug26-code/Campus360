using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models;

[Table("marks")]
public class Marks
{
    [Key]
    [Column("marks_id")]
    public int MarksId { get; set; }

    [Required]
    [Column("student_id")]
    public int StudentId { get; set; }

    [Required]
    [Column("subject_id")]
    public int SubjectId { get; set; }

    [Required, StringLength(50)]
    [Column("exam_type")]
    public string ExamType { get; set; } = string.Empty;

    [StringLength(10)]
    [Column("grade")]
    public string? Grade { get; set; }

    [Required]
    [Range(0, 1000)]
    [Column("marks_got", TypeName = "decimal(5,2)")]
    public decimal MarksGot { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "1000")]
    [Column("total_marks", TypeName = "decimal(5,2)")]
    public decimal TotalMarks { get; set; }

    [StringLength(255)]
    [Column("remark")]
    public string? Remark { get; set; }
}
