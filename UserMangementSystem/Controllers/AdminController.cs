using Microsoft.AspNetCore.Mvc;
using UserMangementSystem.Models;

namespace UserManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManagementdbContext db;
        public AdminController(UserManagementdbContext context)
        {
            db = context;
        }
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult UserList()
        {
            return View();
        }

        public IActionResult PendingUsers()
        {
            return View();
        }

        public IActionResult ActivateUser(int id)
        {
            return RedirectToAction("PendingUsers");
        }

        public IActionResult DeactivateUser(int id)
        {
            return RedirectToAction("UserList");
        }
    }
}