using System.ComponentModel.DataAnnotations;

namespace BookSwap.DTOs
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        // Minimum length must be set here to guide the user based on your Program.cs policy
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 12)] 
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        
        // This maps to your custom 'Name' property in the User entity
        [Required]
        [Display(Name = "Display Name")]
        public string Name { get; set; }
    }
}