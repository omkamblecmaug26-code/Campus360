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

        private void LoadDepartments(int? selectedId = null)
        {
            ViewBag.Departments = new SelectList(
                _departmentService.GetDepartment(),
                "DepartmentId",
                "DepartmentName",
                selectedId
            );
        }

        public IActionResult Index()
        {
            List<Subject> subjects = _subjectService.GetSubject();
            return View(subjects);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDepartments();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Subject subject)
        {
            if (!ModelState.IsValid)
            {
                LoadDepartments(subject.DepartmentId);
                return View(subject);
            }

            try
            {
                _subjectService.AddSubject(subject);
                return RedirectToAction("Index");
            }
            catch (DuplicateSubjectException ex)
            {
                ModelState.AddModelError("SubjectCode", ex.Message);
                LoadDepartments(subject.DepartmentId);
                return View(subject);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                Subject subject = _subjectService.GetSubjectById(id);
                LoadDepartments(subject.DepartmentId);
                return View(subject);
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Subject subject)
        {
            if (id != subject.SubjectId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                LoadDepartments(subject.DepartmentId);
                return View(subject);
            }

            try
            {
                _subjectService.UpdateSubject(subject);
                return RedirectToAction("Index");
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
            catch (DuplicateSubjectException ex)
            {
                ModelState.AddModelError("SubjectCode", ex.Message);
                LoadDepartments(subject.DepartmentId);
                return View(subject);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                Subject subject = _subjectService.GetSubjectById(id);
                return View(subject);
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _subjectService.DeleteSubject(id);
                return RedirectToAction("Index");
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                Subject subject = _subjectService.GetSubjectById(id);
                return View(subject);
            }
            catch (SubjectNotFoundException)
            {
                return NotFound();
            }
        }
    }
}