
using Campus360.Data;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Department>> GetDepartmentAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<Department?> GetDepartmentByIdAsync(int id)
        {
            return await _context.Departments.FindAsync(id);
        }

        public async Task<bool> AddDepartmentAsync(Department department)
        {
            await _context.Departments.AddAsync(department);

            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> UpdateDepartmentAsync(
            Department department)
        {
            Department? existingDepartment =
                await _context.Departments.FindAsync(
                    department.DepartmentId);

            if (existingDepartment == null)
            {
                return false;
            }

            existingDepartment.DepartmentName =
                department.DepartmentName;

            existingDepartment.Description =
                department.Description;

            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            Department? department =
                await _context.Departments.FindAsync(id);

            if (department == null)
            {
                return false;
            }

            _context.Departments.Remove(department);

            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DepartmentExistsAsync(
            string departmentName,
            int? excludedId = null)
        {
            return await _context.Departments.AnyAsync(d =>
                d.DepartmentName == departmentName &&
                (excludedId == null ||
                 d.DepartmentId != excludedId));
        }
    }
}
