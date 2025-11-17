using Campus_System.Models.GroupModels;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.UpdateUser
{
    public class GetTeacherForUpdate
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string TeacherCode { get; set; }
        public string? TeacherRole { get; set; }
        public string? TeacherEmail { get; set; }
        public Boolean TeacherIsConfirmed { get; set; } //+++=
        public DateTime? DateOfBirth { get; set; }
        public string? TeacherPhone { get; set; }
        public string? TeacherAddress { get; set; }
        public DateTime? TeacherLastLogin { get; set; }
        public Boolean TeacherIsActive { get; set; } //+++
        public DateTime? TeacherCreatedOn { get; set; }
        public DateTime DateIssue { get; set; }
        public DateTime? TeacherModifiedOn { get; set; }
        public int? MajorId { get; set; }
        public string? MajorName { get; set; }

        public IEnumerable<ApplicationMajor>? Majors { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateOfBirth.HasValue && DateOfBirth.Value.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Date of birth cannot be in the future.",
                    new[] { nameof(DateOfBirth) });
            }
        }
    }
}
