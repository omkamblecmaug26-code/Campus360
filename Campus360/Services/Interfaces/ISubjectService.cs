
using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<List<Subject>> GetSubjectAsync();

        Task<Subject> GetSubjectByIdAsync(int id);

        Task AddSubjectAsync(Subject subject);

        Task UpdateSubjectAsync(Subject subject);

        Task DeleteSubjectAsync(int id);
    }
}
