using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.UpdateUser
{
    public class GetStudentForUpdate
    {
        public int? StudentId { get; set; } //++++++++++++++++++++
        public string? StudenName { get; set; }
        public string? StudentCode { get; set; }
        public string? StudenRole { get; set; }
        public string? StudenEmail { get; set; }
        public bool StudenIsConfirmed { get; set; }
        public DateTime? DateOfBirth { get; set; } 
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? LastLogin { get; set; } //++++++++++++++++++++
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedOn { get; set; } //++++++++++++++++++++
        public DateTime? ModifiedOn { get; set; } //++++++++++++++++++++
        public DateTime? DateIssue { get; set; } //++++++++++++++++++++
        public StudentStatus? Status { get; set; }
        public double? GPA { get; set; }
        public int? MajorId { get; set; }
        public string? MajorName { get; set; }
        public int? GroupId { get; set; }
        public string? GroupName { get; set; }

        public IEnumerable<ApplicationMajor>? Majors { get; set; }
        public IEnumerable<ApplicationGroup>? Groups { get; set; }
        public IEnumerable<StudentStatus>? StudentStatuses { get; set; }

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
