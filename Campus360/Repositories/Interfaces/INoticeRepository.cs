using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface INoticeRepository
    {
        List<Notice> GetNotices();

        Notice? GetNoticeById(int id);

        List<User> GetFacultyUsers();

        bool FacultyExists(int id);

        void AddNotice(Notice notice);

        void DeleteNotice(Notice notice);

        void SaveChanges();
    }
}