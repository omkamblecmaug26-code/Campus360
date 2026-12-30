using Campus360.Models;

namespace Campus360.Services;

public interface IMarksService
{
    Task<List<Mark>> GetAllAsync();
    Task<Mark> GetByIdAsync(int id);
    Task<List<Mark>> GetByStudentAsync(int studentId);
    Task<Mark> CreateAsync(MarkRequest request);
    Task<Mark> UpdateAsync(int id, MarkRequest request);
    Task DeleteAsync(int id);
}
