using Campus_System.Models.GroupModels;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Profile
{
    public class TeacherDetailViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        [Display(Name = "User Name")]
        public string TeacherName { get; set; }
        public string? TeachertRole { get; set; }


        [Required(ErrorMessage = "User code is required.")]
        [Display(Name = "Teacher code")]
        public string TeacherCode { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Remote(action: "IsEmailAvailable", controller: "Account",
           ErrorMessage = "This email is already registered.")]
        [Display(Name = "Email")]
        public string TeacherEmail { get; set; }
        public bool TeacherEmailConfirmed { get; set; } = false;
        [Required(ErrorMessage = "Phone is required.")]
        [Phone]
        public string TeacherPhone { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? TeacherDob { get; set; }
        public string TeacherAddress { get; set; }
        public int? TeacherMajorId { get; set; }
        public string? TeacherMajorName { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Issue")]
        public DateTime TeacherDateissue { get; set; }

        public IEnumerable<ApplicationMajor>? Majors { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TeacherDob.HasValue && TeacherDob.Value.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Date of birth cannot be in the future.",
                    new[] { nameof(TeacherDob) });
            }
        }
    }
}
