using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.ViewModels.Course;

namespace Campus_System.Services.Interfaces
{
    public interface ICoursesService
    {

        Task<IEnumerable<ApplicationMajor>> GetAllMajor();
        Task<ServiceResult> CreateNewCourse(CourseViewModel courseViewModel);
        Task<List<CourseViewModel>> GetAllCourses();
        Task<List<CourseViewModel>> GetMyCourses(int UserID);
    }
}
