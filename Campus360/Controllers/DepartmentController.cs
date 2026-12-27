using Campus360.Exceptions;
using Campus360.Models;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        public IActionResult Index()
        {
            List<Department> departments = _departmentService.GetDepartment();

            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Department department) {
            if (!ModelState.IsValid)
            {
                return View(department);
            }
            try
            {
                _departmentService.AddDepartment(department);
                return RedirectToAction("Index");
            }
            catch (DuplicateDepartmentException ex) {

                ModelState.AddModelError("DepartmentName", ex.Message);
                return View(department);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id) {
            try
            {
                Department department = _departmentService.GetDepartmentById(id);
                return View(department);
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            try
            {
                _departmentService.UpdateDepartment(department);
                return RedirectToAction("Index");
            }
            catch (DepartmentNotFoundException ex) {
                return NotFound();
            }

            catch(DuplicateDepartmentException ex)
            {
                ModelState.AddModelError("DepartmentName", ex.Message);
                return View(department);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id) {
            try
            {
                Department department = _departmentService.GetDepartmentById(id);
                return View(department);
            }
            catch (DepartmentNotFoundException ex)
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
                _departmentService.DeleteDepartment(id);
                return RedirectToAction("Index");
            }
            catch (DepartmentNotFoundException)
            {
                return NotFound();
            }
        }

        public IActionResult Details(int id)
        {

            try
            {
                Department department = _departmentService.GetDepartmentById(id);
                return View(department);
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound();
            }
        }
    }
}
