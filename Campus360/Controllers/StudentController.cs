using Campus360.Models;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            return View(_studentService.GetStudents());
        }

        public IActionResult Details(int id)
        {
            Student? student = _studentService.GetStudentById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDepartments();

            return View(new StudentForm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentForm form)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _studentService.AddStudent(form);

                    return RedirectToAction("Index");
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        "", "Unable to save student details.");
                }
            }

            LoadDepartments();

            return View(form);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student? student = _studentService.GetStudentById(id);

            if (student == null)
            {
                return NotFound();
            }

            StudentForm form = new StudentForm
            {
                UserId = student.UserId,
                FirstName = student.User.FirstName,
                LastName = student.User.LastName,
                Email = student.User.Email,
                PhoneNumber = student.User.PhoneNumber,
                Address = student.User.Address,
                DepartmentId = student.DepartmentId,
                AdmissionOn = student.AdmissionOn,
                Status = student.Status
            };

            LoadDepartments();

            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, StudentForm form)
        {
            if (id != form.UserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    bool result = _studentService.UpdateStudent(id, form);

                    if (!result)
                    {
                        return NotFound();
                    }

                    return RedirectToAction("Index");
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        "", "Unable to update student details.");
                }
            }

            LoadDepartments();

            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Deactivate(int id)
        {
            if (!_studentService.DeactivateStudent(id))
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }

        private void LoadDepartments()
        {
            ViewBag.Departments = new SelectList(
                _studentService.GetDepartments(),
                "DepartmentId",
                "DepartmentName");
        }
    }
}