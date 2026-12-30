using Campus360.Models;

namespace Campus360.Repositories;

public interface IMarksRepository
{
    Task<List<Mark>> GetAllAsync();
    Task<Mark?> GetByIdAsync(int id);
    Task<List<Mark>> GetByStudentAsync(int studentId);
    Task<bool> ExistsAsync(int studentId, int subjectId, string examType, int? excludeId = null);
    Task AddAsync(Mark mark);
    Task SaveAsync();
    void Remove(Mark mark);
}
