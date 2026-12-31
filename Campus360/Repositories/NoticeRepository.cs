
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

        public async Task<List<Notice>> GetNoticesAsync()
        {
            return await _context.Notices
                .Include(n => n.CreatedBy)
                .OrderByDescending(n => n.CreatedOn)
                .ToListAsync();
        }

        public async Task<Notice?> GetNoticeByIdAsync(int id)
        {
            return await _context.Notices
                .Include(n => n.CreatedBy)
                .FirstOrDefaultAsync(n => n.NoticeId == id);
        }

        public async Task AddNoticeAsync(Notice notice)
        {
            await _context.Notices.AddAsync(notice);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNoticeAsync(Notice notice)
        {
            _context.Notices.Remove(notice);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
