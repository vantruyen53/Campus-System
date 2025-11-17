using Campus_System.ViewModels.Groups;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;

namespace Campus_System.Services.Interfaces
{
    public interface IGroupsService
    {
        Task<IEnumerable<CreateGroupsViewModel>> GetGroupsAsync();
        Task<IEnumerable<ApplicationMajor>> GetAllMajor();
        Task<ServiceResult> CreateNewGroupAsync(CreateGroupsViewModel groupViewModel);

        Task<GroupAddNewMemberViewModel> GetCourseAndTeacher(int GroupId);


        Task<ServiceResult> AddTeacherForGroupCourse(int groupId, int courseId, int teacherId);
    }
}
