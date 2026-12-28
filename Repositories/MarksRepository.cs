using Campus360.Data;
using Campus360.Models;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories;

public class MarksRepository : IMarksRepository
{
    private readonly ApplicationDbContext _context;

    public MarksRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Marks>> GetAllAsync(string? search = null, string? examType = null)
    {
        IQueryable<Marks> query = _context.Marks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search) && int.TryParse(search, out int studentId))
            query = query.Where(m => m.StudentId == studentId);

        if (!string.IsNullOrWhiteSpace(examType))
            query = query.Where(m => m.ExamType == examType);

        return await query.OrderBy(m => m.StudentId)
                          .ThenBy(m => m.SubjectId)
                          .ToListAsync();
    }

    public Task<Marks?> GetByIdAsync(int id) =>
        _context.Marks.FirstOrDefaultAsync(m => m.MarksId == id);

    public Task<bool> ExistsAsync(int studentId, int subjectId, string examType, int? ignoreId = null)
    {
        return _context.Marks.AnyAsync(m =>
            m.StudentId == studentId &&
            m.SubjectId == subjectId &&
            m.ExamType == examType &&
            (!ignoreId.HasValue || m.MarksId != ignoreId.Value));
    }

    public async Task AddAsync(Marks marks)
    {
        _context.Marks.Add(marks);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Marks marks)
    {
        _context.Marks.Update(marks);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Marks marks)
    {
        _context.Marks.Remove(marks);
        await _context.SaveChangesAsync();
    }
}
