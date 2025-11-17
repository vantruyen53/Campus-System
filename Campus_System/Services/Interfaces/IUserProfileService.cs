using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.ViewModels.Profile;
using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;

namespace Campus_System.Services.Interfaces
{
    public interface IUserProfileService
    {
        Task<IEnumerable<ApplicationMajor>> GetAllMajorsAsync();
        Task<(IEnumerable<ApplicationMajor> Majors, IEnumerable<ApplicationGroup> Groups)> GetAllGroupAndMajor();


        Task<List<StudentDetailsViewModel>> GetListStudentsAsync(UserListFilterViewModel filter);
        Task<List<TeacherDetailViewModel>> GetListTeachersAsync(UserListFilterViewModel filter);


        Task<ServiceResult> CreateStudentAsync(StudentDetailsViewModel studentViewModel);
        Task<ServiceResult> CreateTeacherAsync(TeacherDetailViewModel teacherViewModel);


        Task<StudentDetailsViewModel> GetStudentProfileAsync(int userId);
        Task<TeacherDetailViewModel> GetTeacherProfileAsync(int userId);
    }
}
