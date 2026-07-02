using Microsoft.AspNetCore.Mvc;
using UserMangementSystem.Models;

namespace UserManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManagementdbContext db;

        public UserController(UserManagementdbContext context)
        {
            db = context;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Profile(TblUser user)
        {
            return View();
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword)
        {
            return View();
        }

        public IActionResult ChangePhoto()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePhoto(IFormFile photo)
        {
            return RedirectToAction("Profile");
        }
    }
}