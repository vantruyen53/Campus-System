using Campus_System.Models.GroupModels;
using Campus_System.ViewModels.Course;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Major
{
    public class MajorViewModel
    {
        public int? MajorId { get; set; }
        [Required]
        public string MajorName { get; set; }
        [Required]
        [StringLength(20, ErrorMessage = "Description cannot exceed 20 characters.")]
        public string? MajorDescription { get; set; }
        public bool IsActive { get; set; } = true;
        public List<CourseViewModel>? Courses { get; set; }
    }
}
