using _242707L_Assn_2.Models;
using _242707L_Assn_2.ViewModels;
using _242707L_Assn_2.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace _242707L_Assn_2.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public RegisterModel(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [BindProperty]
        public RegisterViewModel Input { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Server-side password complexity verification (same as the ViewModel regex)
            var pattern = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&]).{12,}$";
            if (string.IsNullOrEmpty(Input.Password) || !Regex.IsMatch(Input.Password, pattern))
            {
                ModelState.AddModelError("Input.Password", "Password must be at least12 characters and include upper-case, lower-case, number, and special character.");
                return Page();
            }

            var emailToCheck = (Input.Email ?? string.Empty).Trim().ToLower();
            if (await _db.Users.AnyAsync(m => m.Email.ToLower() == emailToCheck))
            {
                ModelState.AddModelError("Input.Email", "Email already exists");
                return Page();
            }

            string hash = BCrypt.Net.BCrypt.HashPassword(Input.Password);
            string key = _config["EncryptionKey"];
            string encryptedCC = EncryptionHelper.Encrypt(Input.CreditCardNo, key);

            string photoPath = null;

            if (Input.Photo != null)
            {
                // Check JPG only
                var ext = Path.GetExtension(Input.Photo.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg")
                {
                    ModelState.AddModelError("", "Only JPG images allowed");
                    return Page();
                }

                string fileName = Guid.NewGuid() + ext;
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.Photo.CopyToAsync(stream);
                }

                photoPath = "/uploads/" + fileName;
            }
            else
            {
                // Default placeholder image (avoid NULL)
                photoPath = "/uploads/default.jpg";
            }

            var user = new User
            {
                FullName = Input.FullName,
                CreditCardEncrypted = encryptedCC,
                Gender = Input.Gender,
                MobileNo = Input.MobileNo,
                DeliveryAddress = Input.DeliveryAddress,
                Email = Input.Email?.Trim(),
                PasswordHash = hash,
                PhotoPath = photoPath,
                AboutMe = Input.AboutMe,
                PasswordLastChanged = DateTime.Now
            };

            // Add user and save to get Id populated
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // Save password history
            _db.PasswordHistories.Add(new PasswordHistory
            {
                MemberId = user.Id,
                PasswordHash = hash,
                CreatedAt = DateTime.Now
            });

            // Audit log
            _db.AuditLogs.Add(new AuditLog
            {
                Email = user.Email,
                Action = "Register",
                TimeStamp = DateTime.Now
            });

            // Auto-login: create session, audit log, and set client session
            var token = Guid.NewGuid().ToString();

            // Remove old sessions if any
            var old = _db.LoginSessions.Where(s => s.Email == user.Email).ToList();
            _db.LoginSessions.RemoveRange(old);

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
                Action = "Login Success (Auto after Register)",
                TimeStamp = DateTime.Now
            });

            await _db.SaveChangesAsync();

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("SessionToken", token);

            return RedirectToPage("Index");
        }
        public void OnGet()
        {
        }
    }
}
