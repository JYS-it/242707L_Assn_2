using _242707L_Assn_2.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var encryptionKey = builder.Configuration["EncryptionKey"];

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error/500");
}

app.UseStatusCodePagesWithReExecute("/Error/{0}");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseSession();

// Middleware: auto-logout expired sessions and refresh sliding expiration.
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    // Skip static files and auth endpoints to avoid redirect loops
    if (path.StartsWithSegments("/css") || path.StartsWithSegments("/js") || path.StartsWithSegments("/lib") || path.StartsWithSegments("/images") ||
    path.StartsWithSegments("/login") || path.StartsWithSegments("/register") || path.StartsWithSegments("/logout") || path.StartsWithSegments("/error"))
    {
        await next();
        return;
    }

    var email = context.Session.GetString("UserEmail");
    var token = context.Session.GetString("SessionToken");

    if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(token))
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var session = db.LoginSessions.SingleOrDefault(s => s.Email == email && s.SessionId == token);

        if (session == null || session.ExpiresAt < DateTime.Now)
        {
            // Audit and clear session
            if (!string.IsNullOrEmpty(email))
            {
                db.AuditLogs.Add(new AuditLog
                {
                    Email = email,
                    Action = "Session Expired",
                    TimeStamp = DateTime.Now
                });
                db.SaveChanges();
            }

            context.Session.Clear();
            context.Response.Redirect("/Login");
            return;
        }

        // Refresh sliding timeout
        session.LastAccess = DateTime.Now;
        session.ExpiresAt = DateTime.Now.AddMinutes(1);
        db.SaveChanges();
    }

    await next();
});

app.MapRazorPages();

app.Run();
