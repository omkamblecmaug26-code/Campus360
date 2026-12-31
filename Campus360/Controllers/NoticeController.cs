
using Campus360.Models;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Campus360.Controllers
{
    [Authorize]
    public class NoticeController : Controller
    {
        private readonly INoticeService _noticeService;

        public NoticeController(INoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        // GET: Notice
        [Authorize(Roles = "Admin,Faculty,Student")]
        public async Task<IActionResult> Index()
        {
            var notices = await _noticeService.GetNoticesAsync();

            return View(notices);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        // GET: Notice/Details/5
        public async Task<IActionResult> Details(int id)
        {
            Notice? notice =
                await _noticeService.GetNoticeByIdAsync(id);

            if (notice == null)
            {
                return NotFound();
            }

            return View(notice);
        }

        // GET: Notice/Create
        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (User.IsInRole("Admin"))
            {
                await LoadFacultiesAsync();
            }

            return View();
        }

        // POST: Notice/Create
        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoticeForm form)
        {
            if (User.IsInRole("Faculty"))
            {
                string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(userId, out int facultyId))
                {
                    return Forbid();
                }

                form.CreatedByUserId = facultyId;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _noticeService.AddNoticeAsync(form);

                    TempData["Success"] = "Notice created successfully.";

                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            if (User.IsInRole("Admin"))
            {
                await LoadFacultiesAsync();
            }

            return View(form);
        }

        // GET: Notice/Edit/5
        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Notice? notice =
                await _noticeService.GetNoticeByIdAsync(id);

            if (notice == null)
            {
                return NotFound();
            }

            NoticeForm form = new NoticeForm
            {
                NoticeId = notice.NoticeId,
                Title = notice.Title,
                Description = notice.Description
            };

            return View(form);
        }

        // POST: Notice/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Edit(int id, NoticeForm form)
        {
            if (id != form.NoticeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    bool result =
                        await _noticeService.UpdateNoticeAsync(id, form);

                    if (!result)
                    {
                        return NotFound();
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View(form);
        }

        // GET: Notice/Delete/5
        [HttpGet]
        [Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Delete(int id)
        {
            Notice? notice =
                await _noticeService.GetNoticeByIdAsync(id);

            if (notice == null)
            {
                return NotFound();
            }

            return View(notice);
        }

        // POST: Notice/Delete/5
        [HttpPost]
        [Authorize(Roles = "Admin,Faculty")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool result =
                await _noticeService.DeleteNoticeAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load Faculty dropdown
        private async Task LoadFacultiesAsync()
        {
            var faculties =
                await _noticeService.GetFacultyUsersAsync();

            ViewBag.Faculties = new SelectList(
                faculties,
                "Id",
                "FirstName");
        }
    }
}
