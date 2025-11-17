using Campus_System.Models.GroupModels;
using Campus_System.ViewModels.Major;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Course
{
    public class CourseViewModel
    {
        public int? CourseId { get; set; }
        [Required]
        public string CourseName { get; set; }
        [StringLength(20, ErrorMessage = "Name cannot exceed 20 characters.")]
        public string? CourseDescription { get; set; }
        public int? MajorId { get; set; }
        public string? MajorName { get; set; }
    }
}
