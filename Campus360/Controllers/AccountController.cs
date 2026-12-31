
using Campus360.Models;
using Campus360.Services.Interfaces;
using Campus360.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _configuration;

        private readonly RoleManager<IdentityRole<int>> _roleManager;

        private readonly IJwtService _jwtService;




        public AccountController(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    RoleManager<IdentityRole<int>> roleManager,
    IConfiguration configuration,
    IJwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _jwtService = jwtService;
        }

      


        [HttpGet]
        public async Task<IActionResult> AdminRegister()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminRegister(AdminRegisterViewModel model)
        {

            

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Read secret key from configuration
            string? configuredSecretKey =
                _configuration["AdminRegistration:SecretKey"];

            // Validate secret key
            if (string.IsNullOrWhiteSpace(configuredSecretKey) ||
                model.AdminSecretKey != configuredSecretKey)
            {
                ModelState.AddModelError(
                    nameof(model.AdminSecretKey),
                    "Invalid admin secret key.");

                return View(model);
            }

            // Check whether email already exists
            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Email is already registered.");

                return View(model);
            }

            // Create Admin user
            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                CreatedOn = DateTime.UtcNow,
                UpdatedOn = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Assign Admin role
                var roleResult = await _userManager.AddToRoleAsync(user, "Admin");

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }

                    return View(model);
                }

                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Account/SetPassword
        [HttpGet]
        public async Task<IActionResult> SetPassword(
     string email, string token)
        {
            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Invalid password setup link.";
                return RedirectToAction("Login");
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                TempData["Error"] = "This account could not be found.";
                return RedirectToAction("Login");
            }

            var isValid = await _userManager.VerifyUserTokenAsync(
                user,
                _userManager.Options.Tokens.PasswordResetTokenProvider,
                Microsoft.AspNetCore.Identity.UserManager<User>.ResetPasswordTokenPurpose,
                token);

            if (!isValid)
            {
                TempData["Error"] =
                    "Your password has already been set or this setup link has expired. Please log in or contact the administrator for a new link.";

                return RedirectToAction("Login");
            }

            var model = new SetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }


        // POST: Account/SetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetPassword(
            SetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid password setup request.");

                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.Password);

            if (result.Succeeded)
            {
                TempData["Success"] =
                    "Password created successfully. You can now log in.";

                return RedirectToAction("Login", "Account");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");

                return View(model);
            }

            bool passwordValid = await _userManager.CheckPasswordAsync(
                user,
                model.Password);

            if (!passwordValid)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");

                return View(model);
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Count == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No role assigned to this account.");

                return View(model);
            }

            string token = _jwtService.GenerateToken(
                user.Id,
                user.Email!,
                user.FirstName!,
                roles);

            int expiryMinutes = _configuration.GetValue<int>(
                "Jwt:ExpiryMinutes");

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = model.RememberMe
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : DateTimeOffset.UtcNow.AddMinutes(expiryMinutes),
                IsEssential = true
            };

            Response.Cookies.Append(
                "Campus360Auth",
                token,
                cookieOptions);

            if (roles.Contains("Admin"))
                return RedirectToAction("Admin","Dashboard");

            if (roles.Contains("Faculty"))
                return RedirectToAction("Faculty", "Dashboard");

            if (roles.Contains("Student"))
                return RedirectToAction("Student", "Dashboard");

            return Forbid();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete(
                "Campus360Auth",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax
                });

            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

        [Authorize(Roles = "Admin,Student,Faculty")]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Student,Faculty")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
    ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            User? user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Forbid();

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            TempData["Success"] = "Password changed successfully.";

            return RedirectToAction("MyProfile", "Faculties");
        }
    }
}
