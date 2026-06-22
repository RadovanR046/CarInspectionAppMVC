using CarInspectionApp.Data;
using CarInspectionApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarInspectionApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string role, string email, string password)
        {
            if (role == "admin")
            {
                var admin = _context.Admins
                    .FirstOrDefault(a => a.Email == email && a.Password == password);

                if (admin == null)
                {
                    ViewBag.Error = "Invalid admin credentials";
                    return View();
                }

                HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                HttpContext.Session.SetString("Role", "admin");

                return RedirectToAction("Dashboard", "Admin");
            }

            var user = _context.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid user credentials";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", "user");

            return RedirectToAction("Dashboard", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user, string confirmPassword)
        {
            if (user.Password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View(user);
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", "user");

            return RedirectToAction("Dashboard", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}