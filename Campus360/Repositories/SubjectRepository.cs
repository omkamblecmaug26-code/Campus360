
using Campus360.Data;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetSubjectsAsync()
        {
            return await _context.Subjects
                .Include(s => s.Department)
                .ToListAsync();
        }

        public async Task<Subject?> GetSubjectByIdAsync(int id)
        {
            return await _context.Subjects
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.SubjectId == id);
        }

        public async Task<bool> AddSubjectAsync(Subject subject)
        {
            await _context.Subjects.AddAsync(subject);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateSubjectAsync(Subject subject)
        {
            Subject? existing =
                await _context.Subjects.FindAsync(subject.SubjectId);

            if (existing == null)
            {
                return false;
            }

            existing.SubjectName = subject.SubjectName;
            existing.SubjectCode = subject.SubjectCode;
            existing.DepartmentId = subject.DepartmentId;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            Subject? subject =
                await _context.Subjects.FindAsync(id);

            if (subject == null)
            {
                return false;
            }

            _context.Subjects.Remove(subject);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> SubjectCodeExistsAsync(
            string code, int? excludedId = null)
        {
            return await _context.Subjects.AnyAsync(s =>
                s.SubjectCode == code &&
                (excludedId == null || s.SubjectId != excludedId));
        }
    }
}
