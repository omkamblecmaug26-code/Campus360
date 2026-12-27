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

        public List<Subject> GetSubjects()
        {
            return _context.Subjects
                .Include(s => s.Department)
                .ToList();
        }

        public Subject? GetSubjectById(int id)
        {
            return _context.Subjects
                .Include(s => s.Department)
                .FirstOrDefault(s => s.SubjectId == id);
        }

        public bool AddSubject(Subject subject)
        {
            _context.Subjects.Add(subject);
            return _context.SaveChanges() > 0;
        }

        public bool UpdateSubject(Subject subject)
        {
            Subject? existing = _context.Subjects.Find(subject.SubjectId);
            if (existing == null)
                return false;

            existing.SubjectName = subject.SubjectName;
            existing.SubjectCode = subject.SubjectCode;
            existing.DepartmentId = subject.DepartmentId;

            return _context.SaveChanges() > 0;
        }

        public bool DeleteSubject(int id)
        {
            Subject? subject = _context.Subjects.Find(id);
            if (subject == null)
                return false;

            _context.Subjects.Remove(subject);
            return _context.SaveChanges() > 0;
        }

        public bool SubjectCodeExists(string code, int? excludedId = null)
        {
            return _context.Subjects.Any(s =>
                s.SubjectCode == code &&
                (excludedId == null || s.SubjectId != excludedId));
        }
    }
}
