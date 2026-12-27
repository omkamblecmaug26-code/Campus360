using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface IDepartmentService
    {
        List<Department> GetDepartment();

        Department GetDepartmentById(int id);

        void AddDepartment(Department department);

        void UpdateDepartment(Department department);

        void DeleteDepartment(int id);
    }
}
