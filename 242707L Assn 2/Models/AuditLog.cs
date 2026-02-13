namespace _242707L_Assn_2.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Action { get; set; }
        public DateTime TimeStamp { get; set; }
    }
}
