using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<Department>> GetDepartmentAsync();

        Task<Department> GetDepartmentByIdAsync(int id);

        Task AddDepartmentAsync(Department department);

        Task UpdateDepartmentAsync(Department department);

        Task DeleteDepartmentAsync(int id);
    }
}