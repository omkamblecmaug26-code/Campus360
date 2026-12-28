using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus360.Models
{
    public class Marks
    {
        [Key]
        public int MarksId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; } = "";

        [Range(1, 1000)]
        public int TotalMarks { get; set; }

        [Range(0, 1000)]
        public int ObtainedMarks { get; set; }

        [Required]
        public string ExamType { get; set; } = "";

        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; } = DateTime.Today;

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        [NotMapped]
        public double Percentage =>
            TotalMarks == 0 ? 0 :
            (double)ObtainedMarks / TotalMarks * 100;

        [NotMapped]
        public string Result =>
            Percentage >= 40 ? "Pass" : "Fail";
    }
}
