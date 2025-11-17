using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Schedule
{
    public class SemesterViewModel
    {
        public int SemesterId { get; set; }
        [Required(ErrorMessage ="Please enter Semester Code")]
        [StringLength(15, ErrorMessage = "Semester cannot be longer than 15 characters.")]
        public string SemesterCode { get; set; }

        [Required(ErrorMessage = "Please select School Year")]
        public string SchoolYear { get; set; }

        [Required(ErrorMessage = "Please enter Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please enter End Date")]
        public DateTime EndDate { get; set; }
    }
}
