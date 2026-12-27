using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        List<Subject> GetSubjects();
        Subject? GetSubjectById(int id);
        bool AddSubject(Subject subject);
        bool UpdateSubject(Subject subject);
        bool DeleteSubject(int id);
        bool SubjectCodeExists(string code, int? excludedId = null);
    }
}