using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        List<Department> GetDepartment();

        Department? GetDepartmentById(int id);

        bool AddDepartment(Department department);

        bool UpdateDepartment(Department department);

        bool DepartmentExists(string DepartmentName, int? excludedId = null);

        bool DeleteDepartment(int id);

    }
}
