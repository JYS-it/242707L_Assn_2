using Microsoft.EntityFrameworkCore;

namespace _242707L_Assn_2.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<LoginSession> LoginSessions { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }
    }
}
