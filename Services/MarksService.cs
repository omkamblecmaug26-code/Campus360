using Campus360.Models;
using Campus360.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Services;

// Business rules belong here. The repository handles database operations.
public class MarksService : IMarksService
{
    private readonly IMarksRepository _repository;

    public MarksService(IMarksRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Marks>> GetAllAsync(string? search = null, string? examType = null) =>
        _repository.GetAllAsync(search, examType);

    public Task<Marks?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<string?> CreateAsync(Marks marks)
    {
        var validationError = ValidateMarks(marks);
        if (validationError != null)
            return validationError;

        if (await _repository.ExistsAsync(marks.StudentId, marks.SubjectId, marks.ExamType))
            return "Marks already exist for this student, subject and exam type.";

        try
        {
            await _repository.AddAsync(marks);
            return null;
        }
        catch (DbUpdateException)
        {
            return "Could not save marks. Check that the student and subject IDs exist.";
        }
    }

    public async Task<string?> UpdateAsync(Marks marks)
    {
        var validationError = ValidateMarks(marks);
        if (validationError != null)
            return validationError;

        if (await _repository.ExistsAsync(marks.StudentId, marks.SubjectId,
                marks.ExamType, marks.MarksId))
            return "Another marks record already exists for this student, subject and exam type.";

        try
        {
            await _repository.UpdateAsync(marks);
            return null;
        }
        catch (DbUpdateException)
        {
            return "Could not update this marks record. Check the student and subject IDs.";
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var marks = await _repository.GetByIdAsync(id);
        if (marks == null)
            return false;

        await _repository.DeleteAsync(marks);
        return true;
    }

    private static string? ValidateMarks(Marks marks)
    {
        if (marks.MarksGot < 0)
            return "Obtained marks cannot be negative.";

        if (marks.TotalMarks <= 0)
            return "Total marks must be greater than zero.";

        if (marks.MarksGot > marks.TotalMarks)
            return "Obtained marks cannot be greater than total marks.";

        if (string.IsNullOrWhiteSpace(marks.ExamType))
            return "Exam type is required.";

        return null;
    }
}
