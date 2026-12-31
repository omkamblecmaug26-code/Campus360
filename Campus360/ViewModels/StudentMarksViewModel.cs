namespace Campus360.ViewModels;

public class StudentMarkItemViewModel
{
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public string ExamType { get; set; } = string.Empty;
    public decimal MarksGot { get; set; }
    public decimal TotalMarks { get; set; }
    public string? Grade { get; set; }
    public string? Remark { get; set; }

    public decimal Percentage =>
        TotalMarks > 0 ? Math.Round(MarksGot / TotalMarks * 100, 2) : 0;
}

public class StudentMarksViewModel
{
    public List<StudentMarkItemViewModel> Marks { get; set; } = new();

    public decimal TotalMarksObtained => Marks.Sum(x => x.MarksGot);
    public decimal MaximumMarks => Marks.Sum(x => x.TotalMarks);

    public decimal OverallPercentage =>
        MaximumMarks > 0
            ? Math.Round(TotalMarksObtained / MaximumMarks * 100, 2)
            : 0;
}
