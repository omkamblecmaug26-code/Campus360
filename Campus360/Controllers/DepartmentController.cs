using Campus360.Exceptions;
using Campus360.Models;
using Campus360.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: Department
        public async Task<IActionResult> Index()
        {
            var departments = await _departmentService.GetDepartmentAsync();

            return View(departments);
        }

        // GET: Department/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            try
            {
                await _departmentService.AddDepartmentAsync(department);

                return RedirectToAction(nameof(Index));
            }
            catch (DuplicateDepartmentException ex)
            {
                ModelState.AddModelError("DepartmentName", ex.Message);

                return View(department);
            }
        }

        // GET: Department/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var department =
                    await _departmentService.GetDepartmentByIdAsync(id);

                return View(department);
            }
            catch (DepartmentNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Department/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            try
            {
                await _departmentService.UpdateDepartmentAsync(department);

                return RedirectToAction(nameof(Index));
            }
            catch (DepartmentNotFoundException)
            {
                return NotFound();
            }
            catch (DuplicateDepartmentException ex)
            {
                ModelState.AddModelError("DepartmentName", ex.Message);

                return View(department);
            }
        }

        // GET: Department/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var department =
                    await _departmentService.GetDepartmentByIdAsync(id);

                return View(department);
            }
            catch (DepartmentNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Department/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _departmentService.DeleteDepartmentAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (DepartmentNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Department/Details
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var department =
                    await _departmentService.GetDepartmentByIdAsync(id);

                return View(department);
            }
            catch (DepartmentNotFoundException)
            {
                return NotFound();
            }
        }
    }
}