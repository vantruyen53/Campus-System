namespace Campus_System.ViewModels.Groups
{
    public class AssignedCourseViewModel
    {
        public int? Id { get; set; } // GroupCourse Id
        public int? CourseId { get; set; }
        public string CourseName { get; set; }
        public int? TeacherId { get; set; }
        public string? TeacherName { get; set; }
    }
}
