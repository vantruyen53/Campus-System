namespace Campus_System.ViewModels.RollCall
{
    public class RollCallViewModel
    {
        public int GroupCourseId { get; set; }
        public string SemesterName { get; set; }
        public string TeacherName { get; set; }
        public string CourseCode { get; set; }
        public string GroupCode { get; set; }
        public IEnumerable<StudentRowForRollCallViewModel> Students { get; set; }
        public IEnumerable<GroupRowCallViewModel> GroupAssigned { get; set; }
    }
}
