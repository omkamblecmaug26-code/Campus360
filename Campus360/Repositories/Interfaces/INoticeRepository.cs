
using Campus360.Models;

namespace Campus360.Repositories.Interfaces
{
    public interface INoticeRepository
    {
        Task<List<Notice>> GetNoticesAsync();

        Task<Notice?> GetNoticeByIdAsync(int id);

        Task AddNoticeAsync(Notice notice);

        Task DeleteNoticeAsync(Notice notice);

        Task SaveChangesAsync();
    }
}
