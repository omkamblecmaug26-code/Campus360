using Campus360.Models;

namespace Campus360.Repositories;

public interface IMarksRepository
{
    Task<List<Marks>> GetAllAsync(string? search = null, string? examType = null);
    Task<Marks?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int studentId, int subjectId, string examType, int? ignoreId = null);
    Task AddAsync(Marks marks);
    Task UpdateAsync(Marks marks);
    Task DeleteAsync(Marks marks);
}
