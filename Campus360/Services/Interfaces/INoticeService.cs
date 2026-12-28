using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface INoticeService
    {
        List<Notice> GetNotices();

        Notice? GetNoticeById(int id);

        List<User> GetFacultyUsers();

        void AddNotice(NoticeForm form);

        bool UpdateNotice(int id, NoticeForm form);

        bool DeleteNotice(int id);
    }
}