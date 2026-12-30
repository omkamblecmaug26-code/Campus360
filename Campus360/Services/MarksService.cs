using Campus360.Models;
using Campus360.Repositories;
using Campus360.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Services;

public class MarksService : IMarksService
{
    private readonly IMarksRepository _repo;
    public MarksService(IMarksRepository repo) { _repo = repo; }

    public Task<List<Mark>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<Mark>> GetByStudentAsync(int studentId) => _repo.GetByStudentAsync(studentId);
    public async Task<Mark> GetByIdAsync(int id) =>
        await _repo.GetByIdAsync(id) ?? throw new MarksNotFoundException(id);

    public async Task<Mark> CreateAsync(MarkRequest request)
    {
        Validate(request);
        if (await _repo.ExistsAsync(request.StudentId, request.SubjectId, request.ExamType.Trim()))
            throw new DuplicateMarksException();
        var mark = new Mark();
        Copy(request, mark);
        await _repo.AddAsync(mark);
        await SaveAsync();
        return mark;
    }

    public async Task<Mark> UpdateAsync(int id, MarkRequest request)
    {
        Validate(request);
        var mark = await GetByIdAsync(id);
        if (await _repo.ExistsAsync(request.StudentId, request.SubjectId, request.ExamType.Trim(), id))
            throw new DuplicateMarksException();
        Copy(request, mark);
        await SaveAsync();
        return mark;
    }

    public async Task DeleteAsync(int id)
    {
        var mark = await GetByIdAsync(id);
        _repo.Remove(mark);
        await _repo.SaveAsync();
    }

    private static void Validate(MarkRequest r)
    {
        if (r.StudentId <= 0 || r.SubjectId <= 0 || string.IsNullOrWhiteSpace(r.ExamType))
            throw new InvalidMarksException("Student, subject and exam type are required.");
        if (r.ExamType.Trim().Length > 50 || (r.Grade?.Length ?? 0) > 20 || (r.Remark?.Length ?? 0) > 500)
            throw new InvalidMarksException("Text exceeds allowed length.");
        if (r.TotalMarks <= 0 || r.MarksGot < 0 || r.MarksGot > r.TotalMarks)
            throw new InvalidMarksException("Total marks must be positive and marks got must be between zero and total marks.");
        if (r.TotalMarks > 99999999.99m || decimal.Round(r.TotalMarks, 2) != r.TotalMarks || decimal.Round(r.MarksGot, 2) != r.MarksGot)
            throw new InvalidMarksException("Marks must fit decimal(10,2).");
    }

    private static void Copy(MarkRequest r, Mark m)
    {
        m.StudentId = r.StudentId;
        m.SubjectId = r.SubjectId;
        m.ExamType = r.ExamType.Trim();
        m.Grade = r.Grade?.Trim();
        m.MarksGot = r.MarksGot;
        m.TotalMarks = r.TotalMarks;
        m.Remark = r.Remark?.Trim();
    }

    private async Task SaveAsync()
    {
        try { await _repo.SaveAsync(); }
        catch (DbUpdateException ex) when (IsDuplicate(ex))
        { throw new DuplicateMarksException(); }
    }

    // SQL Server unique index violation (2601 or 2627); other DB errors propagate.
    private static bool IsDuplicate(DbUpdateException ex) =>
        ex.InnerException is Microsoft.Data.SqlClient.SqlException sql &&
        (sql.Number == 2601 || sql.Number == 2627);
}
