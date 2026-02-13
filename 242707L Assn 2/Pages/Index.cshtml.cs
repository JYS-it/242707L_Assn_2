using Microsoft.AspNetCore.Http;
using System.Linq;
using _242707L_Assn_2.Helpers;
using _242707L_Assn_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace _242707L_Assn_2.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public string CreditCard { get; set; }
        public User CurrentUser { get; set; }   // 👈 Add this

        public IndexModel(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public IActionResult OnGet()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var token = HttpContext.Session.GetString("SessionToken");

            if (email == null || token == null)
                return RedirectToPage("Login");

            var session = _db.LoginSessions.SingleOrDefault(s => s.Email == email);

            if (session == null || session.SessionId != token || session.ExpiresAt < DateTime.Now)
            {
                HttpContext.Session.Clear();
                return RedirectToPage("Login");
            }

            session.LastAccess = DateTime.Now;
            session.ExpiresAt = DateTime.Now.AddMinutes(1);
            _db.SaveChanges();

            // Load user
            CurrentUser = _db.Users.SingleOrDefault(m => m.Email == email);

            if (CurrentUser != null)
            {
                CreditCard = EncryptionHelper.Decrypt(CurrentUser.CreditCardEncrypted, _config["EncryptionKey"]);
            }

            return Page();
        }
    }

}
