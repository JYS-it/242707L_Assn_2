namespace _242707L_Assn_2.Models
{
    public class LoginSession
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string SessionId { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime LastAccess { get; set; }
        public DateTime ExpiresAt { get; internal set; }
    }
}
