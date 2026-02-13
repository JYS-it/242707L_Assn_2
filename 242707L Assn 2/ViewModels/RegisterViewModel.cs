using System.ComponentModel.DataAnnotations;

namespace _242707L_Assn_2.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string CreditCardNo { get; set; }
        public string Gender { get; set; }
        [Required]
        [Phone]
        public string MobileNo { get; set; }
        public string DeliveryAddress { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{12,}$", ErrorMessage = "Min 12 chars, uppercase, lowercase, number, special")]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
        public IFormFile Photo { get; set; }
        public string AboutMe { get; set; }
    }
}
