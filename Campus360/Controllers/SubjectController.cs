using Campus360.Exceptions;
using Campus360.Models;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Campus360.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ISubjectService _subjectService;
        private readonly IDepartmentService _departmentService;

        public SubjectController(
            ISubjectService subjectService,
            IDepartmentService departmentService)
        {
            _subjectService = subjectService;
            _departmentService = departmentService;
        }

        private async Task LoadDepartmentsAsync(int? selectedId = null)
        {
            var departments = await _departmentService.GetDepartmentAsync();

            ViewBag.Departments = new SelectList(
                departments,
                "DepartmentId",
                "DepartmentName",
                selectedId
            );
        }

        // GET: Subject
        public async Task<IActionResult> Index()
        {
            List<Subject> subjects = await _subjectService.GetSubjectAsync();

            return View(subjects);
        }

        // GET: Subject/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();

            return View();
        }

        // POST: Subject/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(subject.DepartmentId);
                return View(subject);
            }

            try
            {
                await _subjectService.AddSubjectAsync(subject);

                return RedirectToAction(nameof(Index));
            }
            catch (DuplicateSubjectException ex)
            {
                ModelState.AddModelError("SubjectCode", ex.Message);

                await LoadDepartmentsAsync(subject.DepartmentId);

                return View(subject);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);

                await LoadDepartmentsAsync(subject.DepartmentId);

                return View(subject);
            }
        }

        // GET: Subject/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                Subject subject = await _subjectService.GetSubjectByIdAsync(id);

                await LoadDepartmentsAsync(subject.DepartmentId);

                return View(subject);
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Subject/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subject subject)
        {
            if (id != subject.SubjectId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(subject.DepartmentId);

                return View(subject);
            }

            try
            {
                await _subjectService.UpdateSubjectAsync(subject);

                return RedirectToAction(nameof(Index));
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
            catch (DuplicateSubjectException ex)
            {
                ModelState.AddModelError("SubjectCode", ex.Message);

                await LoadDepartmentsAsync(subject.DepartmentId);

                return View(subject);
            }
        }

        // GET: Subject/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Subject subject = await _subjectService.GetSubjectByIdAsync(id);

                return View(subject);
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Subject/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _subjectService.DeleteSubjectAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Subject/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                Subject subject = await _subjectService.GetSubjectByIdAsync(id);

                return View(subject);
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }
    }
}