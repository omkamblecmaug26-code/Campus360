using Campus360.Models;

namespace Campus360.Services;

public interface IMarksService
{
    Task<List<Marks>> GetAllAsync(string? search = null, string? examType = null);
    Task<Marks?> GetByIdAsync(int id);
    Task<string?> CreateAsync(Marks marks);
    Task<string?> UpdateAsync(Marks marks);
    Task<bool> DeleteAsync(int id);
}
