using Campus_System.Models;
using Campus_System.ViewModels.Schedule;

namespace Campus_System.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<List<SemesterViewModel>> GetAllSemesters();
        Task<ServiceResult> CreateNewSemesterAsync(SemesterViewModel semesterViewModel);
        Task<ScheduleViewModel> GetScheduleManagementData(int semesterId);
        Task<ServiceResult> CreateOrUpdateSchedule(CreateScheduleViewModel model);

        Task<ScheduleViewModel> GetTeacherSchedule(int teacherId);
        Task<ScheduleViewModel> GetStudentSchedule(int studentId);
    }
}
