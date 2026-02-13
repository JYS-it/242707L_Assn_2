using _242707L_Assn_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace _242707L_Assn_2.Pages
{
    public class ChangePasswordModel : PageModel
    {
        private readonly AppDbContext _db;

        public ChangePasswordModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public string NewPassword { get; set; }

        public IActionResult OnPost()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var user = _db.Users.Single(m => m.Email == email);

            // ?? PASSWORD HISTORY CHECK (PASTE YOUR CODE HERE)
            var history = _db.PasswordHistories
                .Where(p => p.MemberId == user.Id)
                .OrderByDescending(p => p.CreatedAt)
                .Take(2);

            foreach (var h in history)
            {
                if (BCrypt.Net.BCrypt.Verify(NewPassword, h.PasswordHash))
                {
                    ModelState.AddModelError("", "Cannot reuse last 2 passwords");
                    return Page();
                }
            }

            // Hash new password
            string hash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
            user.PasswordHash = hash;
            user.PasswordLastChanged = DateTime.Now;

            // Save history
            _db.PasswordHistories.Add(new PasswordHistory
            {
                MemberId = user.Id,
                PasswordHash = hash,
                CreatedAt = DateTime.Now
            });

            _db.SaveChanges();
            return RedirectToPage("Index");
        }
        public void OnGet()
        {
        }
    }
}
