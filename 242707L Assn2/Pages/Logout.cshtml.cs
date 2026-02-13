using _242707L_Assn_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace _242707L_Assn_2.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly AppDbContext _db;

        public LogoutModel(AppDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            // Add audit log for logout
            if (!string.IsNullOrEmpty(email))
            {
                _db.AuditLogs.Add(new AuditLog
                {
                    Email = email,
                    Action = "Logout",
                    TimeStamp = DateTime.Now
                });
                _db.SaveChanges();
            }

            HttpContext.Session.Clear();
            Response.Redirect("/Login");
        }
    }
}
