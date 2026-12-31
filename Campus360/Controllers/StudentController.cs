
using Campus360.Models;
using Campus360.Services.Interfaces;
using Campus360.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Campus360.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IEmailService _emailService;

        public StudentController(IStudentService studentService,IEmailService emailService)
        {
            _studentService = studentService;
            _emailService = emailService;
        }

        private bool IsOwner(Student student)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Faculty"))
                return true;

            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(userIdClaim, out int currentUserId)
                   && student.UserId == currentUserId;
        }

        [Authorize(Roles =  "Admin,Faculty")]
        // GET: Student
        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetStudentsAsync();

            return View(students);
        }

        [Authorize(Roles = "Admin,Faculty,Student")]
        // GET: Student/Details/5
        public async Task<IActionResult> Details(int id)
        {
            Student? student =
                await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }
            if (!IsOwner(student))
            {
                return Forbid();
            }

            return View(student);
        }

        [Authorize(Roles = "Admin,Faculty")]
        // GET: Student/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();

            return View(new StudentForm());
        }

        [Authorize(Roles = "Admin,Faculty")]
        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentForm form)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _studentService.AddStudentAsync(form);

                    string resetLink = Url.Action(
                        "SetPassword",
                        "Account",
                        new
                        {
                            email = result.Email,
                            token = result.Token
                        },
                        Request.Scheme)!;

                    string emailBody = $"""
                <h2>Welcome to Campus360!</h2>
                <p>Your student account has been created successfully.</p>
                <p>Please click below to set your password.</p>
                <a href="{resetLink}">Set Your Password</a>
                <p>For security, do not share this link with anyone.</p>
                """;

                    await _emailService.SendEmailAsync(
                        result.Email,
                        "Campus360 - Set Your Password",
                        emailBody);

                    TempData["Success"] =
                        "Student created successfully. Password setup email sent.";

                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (Exception)
                {
                    ModelState.AddModelError(
                        "",
                        "Student account may have been created, but the email could not be sent. Please arrange to resend the setup link.");
                }
            }

            await LoadDepartmentsAsync();
            return View(form);
        }

        [Authorize(Roles = "Admin,Faculty")]
        // GET: Student/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Student? student =
                await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }
            if(student.User == null)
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

            await LoadDepartmentsAsync();

            return View(form);
        }

        [Authorize(Roles = "Admin,Faculty")]
        // POST: Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentForm form)
        {
            if (id != form.UserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    bool result =
                        await _studentService.UpdateStudentAsync(id, form);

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
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        "", "Unable to update student details.");
                }
            }

            await LoadDepartmentsAsync();

            return View(form);
        }

        [Authorize(Roles = "Admin")]
        // POST: Student/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            bool result =
                await _studentService.DeactivateStudentAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load Departments
        private async Task LoadDepartmentsAsync()
        {
            var departments =
                await _studentService.GetDepartmentsAsync();

            ViewBag.Departments = new SelectList(
                departments,
                "DepartmentId",
                "DepartmentName");
        }

        [Authorize(Roles = "Student")]
        [HttpGet]
        public async Task<IActionResult> MyProfile()
        {
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Forbid();
            }

            Student? student =
                await _studentService.GetStudentByIdAsync(userId);

            if (student?.User == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [Authorize(Roles = "Student")]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Forbid();

            Student? student =
                await _studentService.GetStudentByIdAsync(userId);

            if (student?.User == null)
                return NotFound();

            StudentProfileViewModel model = new StudentProfileViewModel
            {
                FirstName = student.User.FirstName,
                LastName = student.User.LastName,
                PhoneNumber = student.User.PhoneNumber ?? string.Empty,
                Address = student.User.Address
            };

            return View(model);
        }

        [Authorize(Roles = "Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
    StudentProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Forbid();

            try
            {
                bool result =
                    await _studentService.UpdateStudentProfileAsync(
                        userId, model);

                if (!result)
                    return NotFound();

                TempData["Success"] =
                    "Your profile has been updated successfully.";

                return RedirectToAction(nameof(MyProfile));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
    }
}
