using Campus_System.Models.GroupModels;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Course
{
    public class CourseManagementViewModel
    {
        public List<CourseViewModel> Courses { get; set; } = new();
        public IEnumerable<ApplicationMajor> Majors { get; set; }

        [Required(ErrorMessage = "Course name is required")]
        public string CourseName { get; set; }
        public string? MajorName { get; set; }

        public string? CourseDescription { get; set; }

        [Required(ErrorMessage = "Please select a major")]
        public int? MajorId { get; set; }
    }
}
