using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;

namespace Campus360.Services
{
    public class NoticeService : INoticeService
    {
        private readonly INoticeRepository _noticeRepository;

        public NoticeService(INoticeRepository noticeRepository)
        {
            _noticeRepository = noticeRepository;
        }

        public List<Notice> GetNotices()
        {
            return _noticeRepository.GetNotices();
        }

        public Notice? GetNoticeById(int id)
        {
            return _noticeRepository.GetNoticeById(id);
        }

        public List<User> GetFacultyUsers()
        {
            return _noticeRepository.GetFacultyUsers();
        }

        public void AddNotice(NoticeForm form)
        {
            if (!_noticeRepository.FacultyExists(
                form.CreatedByUserId))
            {
                throw new InvalidOperationException(
                    "Please select a valid faculty.");
            }

            Notice notice = new Notice
            {
                Title = form.Title.Trim(),
                Description = form.Description.Trim(),
                CreatedByUserId = form.CreatedByUserId,
                CreatedOn = DateTime.Now
            };

            _noticeRepository.AddNotice(notice);
        }

        public bool UpdateNotice(int id, NoticeForm form)
        {
            Notice? notice = _noticeRepository.GetNoticeById(id);

            if (notice == null)
            {
                return false;
            }

            notice.Title = form.Title.Trim();
            notice.Description = form.Description.Trim();

            _noticeRepository.SaveChanges();

            return true;
        }

        public bool DeleteNotice(int id)
        {
            Notice? notice = _noticeRepository.GetNoticeById(id);

            if (notice == null)
            {
                return false;
            }

            _noticeRepository.DeleteNotice(notice);

            return true;
        }
    }
}