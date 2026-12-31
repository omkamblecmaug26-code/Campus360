
using Campus360.Models;
using Campus360.Repositories.Interfaces;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Campus360.Services
{

    public class NoticeService : INoticeService
    {
        private readonly INoticeRepository _noticeRepository;
        private readonly UserManager<User> _userManager;

        public NoticeService(
            INoticeRepository noticeRepository,
            UserManager<User> userManager)
        {
            _noticeRepository = noticeRepository;
            _userManager = userManager;
        }

        public async Task<List<Notice>> GetNoticesAsync()
        {
            return await _noticeRepository.GetNoticesAsync();
        }

        public async Task<Notice?> GetNoticeByIdAsync(int id)
        {
            return await _noticeRepository.GetNoticeByIdAsync(id);
        }

        // Get Faculty accounts using Identity
        public async Task<List<User>> GetFacultyUsersAsync()
        {
            var facultyUsers =
                await _userManager.GetUsersInRoleAsync("Faculty");

            return facultyUsers.ToList();
        }

        // CREATE NOTICE
        public async Task AddNoticeAsync(NoticeForm form)
        {
            User? faculty = await _userManager.FindByIdAsync(
                form.CreatedByUserId.ToString());

            if (faculty == null ||
                !await _userManager.IsInRoleAsync(faculty, "Faculty"))
            {
                throw new InvalidOperationException(
                    "Please select a valid faculty.");
            }

            Notice notice = new Notice
            {
                Title = form.Title.Trim(),
                Description = form.Description.Trim(),
                CreatedByUserId = faculty.Id,
                CreatedOn = DateTime.UtcNow
            };

            await _noticeRepository.AddNoticeAsync(notice);
        }

        // UPDATE NOTICE
        public async Task<bool> UpdateNoticeAsync(
            int id, NoticeForm form)
        {
            Notice? notice =
                await _noticeRepository.GetNoticeByIdAsync(id);

            if (notice == null)
            {
                return false;
            }

            notice.Title = form.Title.Trim();
            notice.Description = form.Description.Trim();

            await _noticeRepository.SaveChangesAsync();

            return true;
        }

        // DELETE NOTICE
        public async Task<bool> DeleteNoticeAsync(int id)
        {
            Notice? notice =
                await _noticeRepository.GetNoticeByIdAsync(id);

            if (notice == null)
            {
                return false;
            }

            await _noticeRepository.DeleteNoticeAsync(notice);

            return true;
        }
    }
}
