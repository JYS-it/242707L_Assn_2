using _242707L_Assn_2.Models;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace _242707L_Assn_2.Middleware
{
 public class SessionValidationMiddleware
 {
 private readonly RequestDelegate _next;

 public SessionValidationMiddleware(RequestDelegate next)
 {
 _next = next;
 }

 public async Task InvokeAsync(HttpContext context, AppDbContext db)
 {
 // Skip validation for static files and login/logout pages
 var path = context.Request.Path.Value?.ToLower();
 if (path.StartsWith("/lib") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/login") || path.StartsWith("/logout") || path.StartsWith("/register") || path.StartsWith("/error"))
 {
 await _next(context);
 return;
 }

 var email = context.Session.GetString("UserEmail");
 var token = context.Session.GetString("SessionToken");

 if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
 {
 // No session -> redirect to login
 context.Session.Clear();
 context.Response.Redirect("/Login");
 return;
 }

 var session = db.LoginSessions.SingleOrDefault(s => s.Email == email && s.SessionId == token);
 if (session == null)
 {
 // Invalid session on server
 context.Session.Clear();
 context.Response.Redirect("/Login");
 return;
 }

 // Check expiry
 if (session.ExpiresAt < DateTime.Now)
 {
 // Remove expired session
 db.LoginSessions.Remove(session);
 db.SaveChanges();
 context.Session.Clear();
 context.Response.Redirect("/Login");
 return;
 }

 // Update last access and extend expiration (sliding)
 session.LastAccess = DateTime.Now;
 session.ExpiresAt = DateTime.Now.AddMinutes(1);
 db.SaveChanges();

 await _next(context);
 }
 }
}