
using Campus360.Models;
using Campus360.Data;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories;

public class MarksRepository : IMarksRepository
{
    private readonly ApplicationDbContext _db;

    public MarksRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<List<Mark>> GetAllAsync()
    {
        return _db.Marks
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToListAsync();
    }

    public Task<Mark?> GetByIdAsync(int id)
    {
        return _db.Marks
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public Task<List<Mark>> GetByStudentAsync(int studentId)
    {
        return _db.Marks
            .AsNoTracking()
            .Where(m => m.StudentId == studentId)
            .OrderBy(m => m.SubjectId)
            .ThenBy(m => m.ExamType)
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(
        int studentId,
        int subjectId,
        string examType,
        int? excludeId = null)
    {
        return _db.Marks.AnyAsync(m =>
            m.StudentId == studentId &&
            m.SubjectId == subjectId &&
            m.ExamType == examType &&
            (!excludeId.HasValue || m.Id != excludeId.Value));
    }

    public async Task AddAsync(Mark mark)
    {
        await _db.Marks.AddAsync(mark);
    }

    public void Remove(Mark mark)
    {
        _db.Marks.Remove(mark);
    }

    public Task SaveAsync()
    {
        return _db.SaveChangesAsync();
    }
}
