using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Campus_System.ViewModels.Course;

namespace Campus_System.ViewModels.Groups
{
    public class GroupAddNewMemberViewModel
    {
        public int GroupId {  get; set; }
        public string GroupCode { get; set; }
        public string MajorName { get; set; }
        public IEnumerable<CourseViewModel> Courses { get; set; }
        public IEnumerable<TeacherAssignedForCourseViewModel> Teachers { get; set; }
        public IEnumerable<AssignedCourseViewModel> AssignedCourses { get; set; }
    }
}
