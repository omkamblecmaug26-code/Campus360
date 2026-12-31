using Campus360.Models;
using Campus360.Services.Interfaces;
using Campus360.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Campus360.Controllers
{
    [Authorize(Roles = "Admin,Faculty")]
    public class FacultiesController : Controller
    {
        private readonly IFacultyService _facultyService;
        private readonly IEmailService _emailService;

        public FacultiesController(IFacultyService facultyService,IEmailService emailService)
        {
            _facultyService = facultyService;
            _emailService = emailService;
        }

        private bool IsOwner(Faculty faculty)
        {
            if (User.IsInRole("Admin"))
                return true;

            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(userIdClaim, out int currentUserId)
                   && faculty.UserId == currentUserId;
        }

        // GET: Faculties
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Index()
        {
            var faculties = await _facultyService.GetFacultiesAsync();

            return View(faculties);
        }


        // GET: Faculties/Details/5
        [Authorize(Roles = "Admin,Faculty")]
        public async Task<IActionResult> Details(int id)
        {
            Faculty? faculty =
                await _facultyService.GetFacultyByIdAsync(id);

            if (faculty == null)
                return NotFound();

            if (!IsOwner(faculty))
                return Forbid();

            return View(faculty);
        }

        [Authorize(Roles ="Admin")]
        // GET: Faculties/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();

            return View(new FacultyForm());
        }

        [Authorize(Roles = "Admin")]
        // POST: Faculties/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FacultyForm form)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(form.DepartmentId);
                return View(form);
            }

            try
            {
                var result = await _facultyService.AddFacultyAsync(form);

                string resetLink = Url.Action(
                    "SetPassword",
                    "Account",
                    new
                    {
                        email = result.Email,
                        token = result.Token
                    },
                    Request.Scheme
                )!;

                string emailBody = $"""
            <h2>Welcome to Campus360!</h2>
            <p>Your faculty account has been created successfully.</p>
            <p>Please click below to set your password.</p>
            <a href="{resetLink}">Set Your Password</a>
            <p>For security, do not share this link with anyone.</p>
            """;

                await _emailService.SendEmailAsync(
                    result.Email,
                    "Campus360 - Set Your Password",
                    emailBody
                );

                TempData["Success"] =
                    "Faculty created successfully. Password setup email sent.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadDepartmentsAsync(form.DepartmentId);
                return View(form);
            }
            catch (Exception)
            {
                ModelState.AddModelError("",
                    "Faculty account may have been created, but the email could not be sent. Please arrange to resend the setup link.");

                await LoadDepartmentsAsync(form.DepartmentId);
                return View(form);
            }
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Faculty? faculty = await _facultyService.GetFacultyByIdAsync(id);

            if (faculty == null)
                return NotFound();

            if (!IsOwner(faculty))
                return Forbid();

            if (faculty.User == null)
                return NotFound();

            if (User.IsInRole("Admin"))
            {
                FacultyForm adminForm = new FacultyForm
                {
                    FirstName = faculty.User.FirstName,
                    LastName = faculty.User.LastName,
                    Email = faculty.User.Email ?? string.Empty,
                    PhoneNumber = faculty.User.PhoneNumber ?? string.Empty,
                    Address = faculty.User.Address,
                    DepartmentId = faculty.DepartmentId,
                    Specialization = faculty.Specialization,
                    Designation = faculty.Designation
                };

                await LoadDepartmentsAsync(adminForm.DepartmentId);

                return View("Edit", adminForm);
            }

            FacultyProfileViewModel facultyForm = new FacultyProfileViewModel
            {
                FirstName = faculty.User.FirstName,
                LastName = faculty.User.LastName,
                PhoneNumber = faculty.User.PhoneNumber ?? string.Empty,
                Address = faculty.User.Address
            };

            return View("EditProfile", facultyForm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FacultyForm form)
        {
            Faculty? faculty =
                await _facultyService.GetFacultyByIdAsync(id);

            if (faculty == null)
                return NotFound();

            if (!IsOwner(faculty))
                return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(form.DepartmentId);
                return View(form);
            }

            try
            {
                bool result =
                    await _facultyService.UpdateFacultyAsync(id, form);

                if (!result)
                    return NotFound();

                if (User.IsInRole("Admin"))
                    return RedirectToAction(nameof(Index));

                return RedirectToAction("Faculty", "Dashboard");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadDepartmentsAsync(form.DepartmentId);
                return View(form);
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: Faculties/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Faculty? faculty =
                await _facultyService.GetFacultyByIdAsync(id);

            if (faculty == null)
            {
                return NotFound();
            }

            return View(faculty);
        }

        [Authorize(Roles = "Admin")]
        // POST: Faculties/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool result = await _facultyService.DeleteFacultyAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load Departments dropdown
        private async Task LoadDepartmentsAsync(int? selectedId = null)
        {
            var departments =
                await _facultyService.GetDepartmentsAsync();

            ViewBag.Departments = new SelectList(
                departments,
                "DepartmentId",
                "DepartmentName",
                selectedId
            );
        }

        [Authorize(Roles = "Faculty")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
    FacultyProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("EditProfile", model);
            }

            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                return Forbid();
            }

            try
            {
                bool result = await _facultyService.UpdateFacultyProfileAsync(
                    currentUserId, model);

                if (!result)
                {
                    return NotFound();
                }

                TempData["Success"] = "Your profile has been updated successfully.";

                return RedirectToAction("MyProfile");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("EditProfile", model);
            }
        }

        [Authorize(Roles = "Faculty")]
        [HttpGet]
        public async Task<IActionResult> MyProfile()
        {
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Forbid();
            }

            // UserId is the primary key of your Faculty model
            Faculty? faculty =
                await _facultyService.GetFacultyByIdAsync(userId);

            if (faculty?.User == null)
            {
                return NotFound();
            }

           

            return View("MyProfile", faculty);
        }
    }
}