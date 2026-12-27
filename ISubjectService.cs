using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface ISubjectService
    {
        List<Subject> GetSubject();
        Subject GetSubjectById(int id);
        void AddSubject(Subject subject);
        void UpdateSubject(Subject subject);
        void DeleteSubject(int id);
    }
}