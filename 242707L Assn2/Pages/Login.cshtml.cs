using _242707L_Assn_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace _242707L_Assn_2.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _db;

        public LoginModel(AppDbContext db) { _db = db; }

        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string Password { get; set; }

        public IActionResult OnPost()
        {
            var user = _db.Users.SingleOrDefault(m => m.Email == Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login");
                return Page();
            }

            // If user is locked, check expiry
            if (user.IsLocked)
            {
                if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.Now)
                {
                    ModelState.AddModelError("", "Account locked");
                    return Page();
                }
                else
                {
                    // Lockout expired: reset
                    user.IsLocked = false;
                    user.FailedLoginCount = 0;
                    user.LockoutEnd = null;
                    _db.SaveChanges();
                }
            }

            if (!BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash))
            {
                // Increment failure count and log audit
                user.FailedLoginCount++;
                _db.AuditLogs.Add(new AuditLog
                {
                    Email = user.Email,
                    Action = $"Login Failed ({user.FailedLoginCount})",
                    TimeStamp = DateTime.Now
                });

                // Lock account after 3 consecutive failures
                if (user.FailedLoginCount >= 3)
                {
                    user.IsLocked = true;
                    user.LockoutEnd = DateTime.Now.AddMinutes(5);
                    _db.AuditLogs.Add(new AuditLog
                    {
                        Email = user.Email,
                        Action = "Account Locked",
                        TimeStamp = DateTime.Now
                    });
                }

                _db.SaveChanges();

                ModelState.AddModelError("", "Invalid login");
                return Page();
            }

            // Successful login: reset failure count
            user.FailedLoginCount = 0;
            user.IsLocked = false;
            user.LockoutEnd = null;

            // Generate token
            var token = Guid.NewGuid().ToString();

            // Remove old sessions (single login enforcement)
            var old = _db.LoginSessions.Where(s => s.Email == user.Email).ToList();
            _db.LoginSessions.RemoveRange(old);

            // Create session
            _db.LoginSessions.Add(new LoginSession
            {
                Email = user.Email,
                SessionId = token,
                LoginTime = DateTime.Now,
                LastAccess = DateTime.Now,
                ExpiresAt = DateTime.Now.AddMinutes(1)
            });

            _db.AuditLogs.Add(new AuditLog
            {
                Email = user.Email,
                Action = "Login Success",
                TimeStamp = DateTime.Now
            });

            _db.SaveChanges();

            // Store in client session
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("SessionToken", token);

            return RedirectToPage("Index");
        }

        public void OnGet()
        {
        }
    }
}
