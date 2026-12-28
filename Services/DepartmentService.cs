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


        public void AddDepartment(Department department)
        {
            if (_departmentRepository.DepartmentExists(department.DepartmentName)) 
            {
                throw new DuplicateDepartmentException("Department Already Exists.");
            }

            bool result =  _departmentRepository.AddDepartment(department);
            if (!result)
            {
                throw new InvalidOperationException("Unable to add department.");
            }
        }

        public void DeleteDepartment(int id)
        {
            bool result = _departmentRepository.DeleteDepartment(id);

            if (!result)
            {
                throw new DepartmentNotFoundException("Department Not Found.");
            }
        }

        public List<Department> GetDepartment()
        {
            return _departmentRepository.GetDepartment();
        }

        public Department GetDepartmentById(int id)
        {
           
            Department?  department = _departmentRepository.GetDepartmentById(id);

            if(department == null)
            {
                throw new DepartmentNotFoundException(
                    "Department not found or could not be updated.");
            }
            return department;
        }

        public void UpdateDepartment(Department department)
        {
            if (_departmentRepository.DepartmentExists(
                department.DepartmentName, department.DepartmentId))
            {
                throw new DuplicateDepartmentException(
                    "Another department with this name already exists.");
            }

            bool result = _departmentRepository.UpdateDepartment(department);

            if (!result)
            {
                throw new DepartmentNotFoundException(
                    "Department not found or could not be updated.");
            }
        }
    }
}
