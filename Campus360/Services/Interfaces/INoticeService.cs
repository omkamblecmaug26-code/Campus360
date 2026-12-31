
using Campus360.Models;

namespace Campus360.Services.Interfaces
{
    public interface INoticeService
    {
        Task<List<Notice>> GetNoticesAsync();

        Task<Notice?> GetNoticeByIdAsync(int id);

        Task<List<User>> GetFacultyUsersAsync();

        Task AddNoticeAsync(NoticeForm form);

        Task<bool> UpdateNoticeAsync(int id, NoticeForm form);

        Task<bool> DeleteNoticeAsync(int id);
    }
}
