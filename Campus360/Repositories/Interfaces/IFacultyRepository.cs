
using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface IFacultyRepository
    {
        Task<List<Faculty>> GetFacultiesAsync();

        Task<Faculty?> GetFacultyByIdAsync(int id);

        Task<List<Department>> GetDepartmentsAsync();

        Task<bool> DepartmentExistsAsync(int id);

        Task AddFacultyAsync(Faculty faculty);

        Task SaveChangesAsync();
    }
}
