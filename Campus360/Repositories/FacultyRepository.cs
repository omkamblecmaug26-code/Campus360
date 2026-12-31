
using Campus360.Data;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly ApplicationDbContext _context;

        public FacultyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Faculty>> GetFacultiesAsync()
        {
            return await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Department)
                .ToListAsync();
        }

        public async Task<Faculty?> GetFacultyByIdAsync(int id)
        {
            return await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Department)
                .FirstOrDefaultAsync(f => f.UserId == id);
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _context.Departments
                .ToListAsync();
        }

        public async Task<bool> DepartmentExistsAsync(int id)
        {
            return await _context.Departments
                .AnyAsync(d => d.DepartmentId == id);
        }

        public async Task AddFacultyAsync(Faculty faculty)
        {
            await _context.Faculties.AddAsync(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
