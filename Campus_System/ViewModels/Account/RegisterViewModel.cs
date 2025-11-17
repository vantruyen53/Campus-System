using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        [StringLength(50, ErrorMessage = "Full Name cannot be longer than 50 characters.")]
        public string Fullname { get; set; } = null!;


        [Required(ErrorMessage = "Email Id is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [Remote(action: "IsEmailAvailable", controller: "Account")]
        public string Email { get; set; } = null!;


        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = null!;


        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
