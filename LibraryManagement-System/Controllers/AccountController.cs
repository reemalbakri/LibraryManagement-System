
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Web.Mvc;
using LibraryManagement_System.Models;
using LibraryManagement_System.ViewModels;

namespace LibraryManagement_System.Controllers
{
    public class AccountController : Controller
    {
        // Display registration page
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // Receive registration form and save user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using (LibraryContext db = new LibraryContext())
            {
                string email = model.Email.Trim().ToLower();

                // Check whether email already exists
                bool emailExists = db.Users.Any(
                    u => u.Email.ToLower() == email
                );

                if (emailExists)
                {
                    ModelState.AddModelError(
                        "Email",
                        "This email is already registered."
                    );

                    return View(model);
                }

                // Generate a secure password salt and hash
                byte[] salt = new byte[16];

                using (var random = RandomNumberGenerator.Create())
                {
                    random.GetBytes(salt);
                }

                byte[] passwordHash;

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    model.Password, salt, 100000))
                {
                    passwordHash = pbkdf2.GetBytes(32);
                }

                User newUser = new User
                {
                    FullName = model.FullName.Trim(),
                    Email = email,
                    PasswordHash = Convert.ToBase64String(passwordHash),
                    PasswordSalt = Convert.ToBase64String(salt),
                    Role = "Member",
                    CreatedAt = DateTime.UtcNow
                };

                db.Users.Add(newUser);
                db.SaveChanges();
            }

            TempData["SuccessMessage"] =
                "Your account has been created successfully! Please sign in.";

            return RedirectToAction("Login");
        }

        // Display login page
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // Process login form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (LibraryContext db = new LibraryContext())
            {
                string email = model.Email.Trim().ToLower();

                User user = db.Users.FirstOrDefault(
                    u => u.Email.ToLower() == email
                );

                if (user == null)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                byte[] salt = Convert.FromBase64String(user.PasswordSalt);
                byte[] storedHash = Convert.FromBase64String(user.PasswordHash);

                byte[] enteredHash;

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    model.Password, salt, 100000))
                {
                    enteredHash = pbkdf2.GetBytes(32);
                }

                if (!System.Linq.Enumerable.SequenceEqual(storedHash, enteredHash))
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                Session["UserID"] = user.UserId;
                Session["UserName"] = user.FullName;
                Session["UserEmail"] = user.Email;
                Session["UserRole"] = user.Role;
            }

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Index", "Home");
        }


    }
}
