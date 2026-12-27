using Campus360.Data;
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Repositories
{
    public class NoticeRepository : INoticeRepository
    {
        private readonly ApplicationDbContext _context;

        public NoticeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Notice> GetNotices()
        {
            return _context.Notices
                .Include(n => n.CreatedBy)
                .OrderByDescending(n => n.CreatedOn)
                .ToList();
        }

        public Notice? GetNoticeById(int id)
        {
            return _context.Notices
                .Include(n => n.CreatedBy)
                .FirstOrDefault(n => n.NoticeId == id);
        }

        public List<User> GetFacultyUsers()
        {
            return _context.Users
                .Where(u => u.Role == "Faculty")
                .ToList();
        }

        public bool FacultyExists(int id)
        {
            return _context.Users.Any(u =>
                u.UserId == id && u.Role == "Faculty");
        }

        public void AddNotice(Notice notice)
        {
            _context.Notices.Add(notice);
            _context.SaveChanges();
        }

        public void DeleteNotice(Notice notice)
        {
            _context.Notices.Remove(notice);
            _context.SaveChanges();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}