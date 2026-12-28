using Campus360.Data;
using Campus360.Models;
using Campus360.Repositories.Interfaces;

namespace Campus360.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context) 
        {
            _context = context;
        }

        public List<Department> GetDepartment()
        {
            return _context.Departments.ToList();
        }

        public Department? GetDepartmentById(int id)
        {
            return _context.Departments.Find(id);
        }

        public bool AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            int rowAffected = _context.SaveChanges(); // returns how many rows are affected
            return rowAffected > 0;
        }

        public bool UpdateDepartment(Department department)
        {
            Department? department1 = _context.Departments.Find(department.DepartmentId);

            if (department1 == null) {
                return false;
            }

            department1.DepartmentName = department.DepartmentName;
            department1.Description = department.Description;
            int rowAffected = _context.SaveChanges();

            return (rowAffected > 0);

        }

        public bool DeleteDepartment(int id)
        {
            Department? department = _context.Departments.Find(id);
            if (department == null) {

                return false;
            }

            _context.Departments.Remove(department);
            int rowAfftected = _context.SaveChanges();

            return ( rowAfftected > 0);
        }

        public bool DepartmentExists(string departmentName, int? excludedId = null)
        {
            return _context.Departments.Any(d =>
                d.DepartmentName == departmentName &&
                (excludedId == null || d.DepartmentId != excludedId));
        }
    }
}
