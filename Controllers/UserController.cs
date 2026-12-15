using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("UserName");
            UserMaster user = new UserMaster
            {
                UserName = username
            };
            return View(user);
        }
    }
}
