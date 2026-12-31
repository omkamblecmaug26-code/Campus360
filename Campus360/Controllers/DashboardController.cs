using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers
{
    public class DashboardController : Controller
    {
        // Admin Dashboard
        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            return View();
        }

        // Faculty Dashboard
        [Authorize(Roles = "Faculty")]
        public IActionResult Faculty()
        {
            return View();
        }

        // Student Dashboard
        [Authorize(Roles = "Student")]
        public IActionResult Student()
        {
            return View();
        }
    }
}