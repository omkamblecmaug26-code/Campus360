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

        public List<Student> GetStudents()
        {
            return _context.Students
                .Include(s => s.User)
                .Include(s => s.Department)
                .ToList();
        }

        public Student? GetStudentById(int id)
        {
            return _context.Students
                .Include(s => s.User)
                .Include(s => s.Department)
                .FirstOrDefault(s => s.UserId == id);
        }

        public List<Department> GetDepartments()
        {
            return _context.Departments.ToList();
        }

        public bool DepartmentExists(int id)
        {
            return _context.Departments
                .Any(d => d.DepartmentId == id);
        }

        public bool EmailExists(string email, int? excludedId = null)
        {
            return _context.Users.Any(u =>
                u.Email == email &&
                (excludedId == null || u.UserId != excludedId));
        }

        public bool PhoneExists(string phone, int? excludedId = null)
        {
            return _context.Users.Any(u =>
                u.PhoneNumber == phone &&
                (excludedId == null || u.UserId != excludedId));
        }

        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}