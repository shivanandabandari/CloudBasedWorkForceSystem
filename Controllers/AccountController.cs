using System.Security.Claims;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Helpers;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{

    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHelper _passwordHelper;

        public AccountController(AppDbContext context, PasswordHelper passwordHelper)
        {
            _context = context;
            _passwordHelper = passwordHelper;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Register model)
        {
            if (ModelState.IsValid)
            {
                bool userExists = _context.UserMasters.Any(u => u.UserName == model.UserName);

                if (userExists)
                {
                    ViewBag.Message = "Username already exists";
                    return View(model);
                }

                if(model.UserName.Length < 8)
                {
                    ViewBag.Message = "UserName must not be less than 8 characters.";
                    return View(model);
                }

                UserMaster user = new UserMaster()
                {
                    UserId = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper(),
                    UserName = model.UserName,
                    UserPassword = model.UserPassword,
                    UserType = "User"
                };

                user.UserPassword = PasswordHelper.HashPassword(user, model.UserPassword);

                _context.UserMasters.Add(user);
                _context.SaveChanges();
                TempData["SucessMessage"] = "Registration successful. Please Login.";

                return RedirectToAction("Login",
                       new { role = "User" });
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string role)
        {
            var model = new Login();
            model.UserType = role;
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _context.UserMasters
                .FirstOrDefault(u => u.UserName == model.UserName);

            if (user == null)
            {
                ViewBag.Message = "Invalid username or password";
                return View(model);
            }

            bool isValidPassword = _passwordHelper.VerifyPassword(user, model.UserPassword);

            if (!isValidPassword)
            {
                ViewBag.Message = "Invalid username or password";
                return View(model);
            }

            HttpContext.Session.SetString("UserType", user.UserType);
            HttpContext.Session.SetString("UserName", user.UserName);

            // ✅ Create Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("UserId", user.UserId),
                new Claim(ClaimTypes.Role, user.UserType)
            };

            var claimsIdentity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
            };

            // ✅ Sign In
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );

            // ✅ Redirect based on role
            if (user.UserType == "User")
                return RedirectToAction("Index", "User");

            return RedirectToAction("Index", "Admin");
        }

        public async Task<IActionResult> Logout()
        {

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Logged out successfully!";
            return RedirectToAction("Index", "Home");
        }

    }
}

