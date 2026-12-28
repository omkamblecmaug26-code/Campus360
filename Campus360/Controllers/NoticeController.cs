using Campus360.Models;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Campus360.Controllers
{
    public class NoticeController : Controller
    {
        private readonly INoticeService _noticeService;

        public NoticeController(INoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        public IActionResult Index()
        {
            return View(_noticeService.GetNotices());
        }

        public IActionResult Details(int id)
        {
            Notice? notice = _noticeService.GetNoticeById(id);

            if (notice == null)
            {
                return NotFound();
            }

            return View(notice);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadFaculties();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NoticeForm form)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _noticeService.AddNotice(form);

                    return RedirectToAction("Index");
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            LoadFaculties();

            return View(form);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Notice? notice = _noticeService.GetNoticeById(id);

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, NoticeForm form)
        {
            if (id != form.NoticeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (!_noticeService.UpdateNotice(id, form))
                {
                    return NotFound();
                }

                return RedirectToAction("Index");
            }

            return View(form);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Notice? notice = _noticeService.GetNoticeById(id);

            if (notice == null)
            {
                return NotFound();
            }

            return View(notice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_noticeService.DeleteNotice(id))
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }

        private void LoadFaculties()
        {
            ViewBag.Faculties = new SelectList(
                _noticeService.GetFacultyUsers(),
                "UserId",
                "FirstName");
        }
    }
}