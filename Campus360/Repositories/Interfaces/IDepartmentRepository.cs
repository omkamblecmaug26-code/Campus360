
using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetDepartmentAsync();

        Task<Department?> GetDepartmentByIdAsync(int id);

        Task<bool> AddDepartmentAsync(Department department);

        Task<bool> UpdateDepartmentAsync(Department department);

        Task<bool> DeleteDepartmentAsync(int id);

        Task<bool> DepartmentExistsAsync(
            string departmentName,
            int? excludedId = null);
    }
}
