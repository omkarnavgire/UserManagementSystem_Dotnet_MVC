using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UserMangementSystem.Models;
using UserMangementSystem.Services;

namespace UserMangementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManagementdbContext db;
        private readonly EmailService emailService;
        private readonly PasswordService passwordService;
        private readonly IWebHostEnvironment env;

        public AccountController(UserManagementdbContext context,
                                 EmailService emailService,
                                 PasswordService passwordService,
                                 IWebHostEnvironment environment)
        {
            db = context;
            this.emailService = emailService;
            this.passwordService = passwordService;
            env = environment;
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Roles = new SelectList(db.TblRoles, "RoleId", "RoleName");
            return View();
        }

        [HttpPost]
        public IActionResult Register(TblUser user, IFormFile? ProfilePhoto)
        {
            ViewBag.Roles = new SelectList(db.TblRoles, "RoleId", "RoleName");

            if (db.TblUsers.Any(x => x.EmailAddress == user.EmailAddress))
            {
                ViewBag.Error = "Email Address already exists.";
                return View(user);
            }
            string password = passwordService.GeneratePassword();
            if (ProfilePhoto != null)
            {
                string folder = Path.Combine(env.WebRootPath, "Uploads");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(ProfilePhoto.FileName);
                string path = Path.Combine(folder, fileName);
                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    ProfilePhoto.CopyTo(stream);
                }
                user.ProfilePhoto = fileName;
            }

            user.Password = password;
            user.IsActive = false;
            user.RegistrationDate = DateTime.Now;

            db.TblUsers.Add(user);
            db.SaveChanges();

            string role = db.TblRoles
                            .First(x => x.RoleId == user.RoleId)
                            .RoleName;

            string body = "<h2>Welcome " + user.UserName + "</h2>" +
                          "<br/>Username : " + user.EmailAddress +
                          "<br/>Password : " + password +
                          "<br/>Role : " + role +
                          "<br/><br/>Your account is waiting for Admin Approval.";

            emailService.SendEmail(
                user.EmailAddress,
                "Registration Successful",
                body);

            TempData["Success"] = "Registration Successful.";

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.TblUsers.FirstOrDefault(x =>
                x.EmailAddress == email &&
                x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Email or Password.";
                return View();
            }

            if (!user.IsActive)
            {
                ViewBag.Error = "Your Account is waiting for Admin Approval.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetInt32("RoleId", user.RoleId);

            if (user.RoleId == 1)
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Dashboard", "User");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            var user = db.TblUsers.FirstOrDefault(x => x.EmailAddress == email);

            if (user == null)
            {
                ViewBag.Error = "Email Address not found.";
                return View();
            }

            string newPassword = passwordService.GeneratePassword();

            user.Password = newPassword;

            db.SaveChanges();

            string body = "<h2>Password Reset</h2>" +
                          "<br/>Hello " + user.UserName +
                          "<br/>Username : " + user.EmailAddress +
                          "<br/>New Password : " + newPassword;

            emailService.SendEmail(
                user.EmailAddress,
                "Forgot Password",
                body);

            TempData["Success"] = "New Password sent to your Email.";

            return RedirectToAction("Login");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}