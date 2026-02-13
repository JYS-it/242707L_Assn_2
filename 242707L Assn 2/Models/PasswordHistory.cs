namespace _242707L_Assn_2.Models
{
    public class PasswordHistory
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
