
using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        Task<List<Subject>> GetSubjectsAsync();

        Task<Subject?> GetSubjectByIdAsync(int id);

        Task<bool> AddSubjectAsync(Subject subject);

        Task<bool> UpdateSubjectAsync(Subject subject);

        Task<bool> DeleteSubjectAsync(int id);

        Task<bool> SubjectCodeExistsAsync(
            string code, int? excludedId = null);
    }
}
