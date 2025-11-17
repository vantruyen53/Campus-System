using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.ViewModels.Profile;
using Campus_System.ViewModels.UpdateUser;

namespace Campus_System.Services.Interfaces
{
    public interface IUpdateService
    {
        Task<GetStudentForUpdate> GetEmptyUpdateModel();

        //GET LIST FOR DROPDOWN
        Task<IEnumerable<ApplicationMajor>> GetAllMajorsAsync();
        Task<(IEnumerable<ApplicationMajor> Majors, IEnumerable<ApplicationGroup> Groups)> GetAllGroupAndMajorAsync();


        //GET INFOR FOR EDIT
        Task<GetStudentForUpdate> GetStudentForEditAsync(string studentCode);
        Task<GetTeacherForUpdate> GetTeacherForEditAsync(string teacherCode);


        //UPDATE INFORMATION
        Task<ServiceResult> UpdateStudentInforAsync(GetStudentForUpdate studentForUpdate);
        Task<ServiceResult> UpdateTeacherInforAsync(GetTeacherForUpdate teacherForUpdate);


    }
}
