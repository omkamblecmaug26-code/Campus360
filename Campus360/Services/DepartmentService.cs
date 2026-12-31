using Campus360.Exceptions;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;

namespace Campus360.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task AddDepartmentAsync(Department department)
        {
            if (await _departmentRepository.DepartmentExistsAsync(
                department.DepartmentName))
            {
                throw new DuplicateDepartmentException(
                    "Department Already Exists.");
            }

            bool result = await _departmentRepository.AddDepartmentAsync(department);

            if (!result)
            {
                throw new InvalidOperationException(
                    "Unable to add department.");
            }
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            bool result = await _departmentRepository.DeleteDepartmentAsync(id);

            if (!result)
            {
                throw new DepartmentNotFoundException(
                    "Department Not Found.");
            }
        }

        public async Task<List<Department>> GetDepartmentAsync()
        {
            return await _departmentRepository.GetDepartmentAsync();
        }

        public async Task<Department> GetDepartmentByIdAsync(int id)
        {
            Department? department =
                await _departmentRepository.GetDepartmentByIdAsync(id);

            if (department == null)
            {
                throw new DepartmentNotFoundException(
                    "Department not found or could not be updated.");
            }

            return department;
        }

        public async Task UpdateDepartmentAsync(Department department)
        {
            if (await _departmentRepository.DepartmentExistsAsync(
                department.DepartmentName,
                department.DepartmentId))
            {
                throw new DuplicateDepartmentException(
                    "Another department with this name already exists.");
            }

            bool result =
                await _departmentRepository.UpdateDepartmentAsync(department);

            if (!result)
            {
                throw new DepartmentNotFoundException(
                    "Department not found or could not be updated.");
            }
        }
    }
}