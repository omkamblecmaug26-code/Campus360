
using Campus360.Data;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.Department)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.User)
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.UserId == id);
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<bool> DepartmentExistsAsync(int id)
        {
            return await _context.Departments
                .AnyAsync(d => d.DepartmentId == id);
        }

        public async Task<bool> EmailExistsAsync(
            string email, int? excludedId = null)
        {
            return await _context.Users.AnyAsync(u =>
                u.Email == email &&
                (excludedId == null || u.Id != excludedId));
        }

        public async Task<bool> PhoneExistsAsync(
            string phone, int? excludedId = null)
        {
            return await _context.Users.AnyAsync(u =>
                u.PhoneNumber == phone &&
                (excludedId == null || u.Id != excludedId));
        }

        public async Task AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
