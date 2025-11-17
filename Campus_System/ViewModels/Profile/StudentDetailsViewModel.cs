using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Profile
{
    public class StudentDetailsViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        [Display(Name = "User Name")]
        public string StudentName { get; set; }
        public string StudentRole { get; set; } //xxxxxxxxxxx

        [Required(ErrorMessage = "User code is required.")]
        [Display(Name = "User code")]
        public string StudentCode { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Remote(action: "IsEmailAvailable", controller: "Account",
           ErrorMessage = "This email is already registered.")]
        [Display(Name = "Email")]
        public string StudentEmail { get; set; }
        public bool StudentEmailConfirmed { get; set; } = false; //xxxxxx

        public string StudentPhone { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? StudentDob { get; set; }
        public string StudentAddress { get; set; }
        public int? StudentMajorId { get; set; }  //-----
        public string? StudentMajor { get; set; } //-----

        [DataType(DataType.Date)]
        [Display(Name = "Date Issue")]
        public DateTime  StudentDateissue { get; set; }
        public StudentStatus? StudentStatus { get; set; } //xxxxxxxxx
        public double? StudentGPA { get; set; }
        public int? StudentGroupid { get; set; }  //-----
        public string? StudentGroup { get; set; } //------------
        public DateTime? CreatedOn { get; set; } //-xxxxxxxxx

        public IEnumerable<ApplicationMajor>? Majors { get; set; }
        public IEnumerable<ApplicationGroup>? Groups { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StudentDob.HasValue && StudentDob.Value.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Date of birth cannot be in the future.",
                    new[] { nameof(StudentDob) });
            }
        }
    }
}
