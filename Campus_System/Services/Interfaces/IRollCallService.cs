using Campus_System.Models;
using Campus_System.ViewModels.RollCall;

namespace Campus_System.Services.Interfaces
{
    public interface IRollCallService
    {
        Task<RollCallViewModel> GetGroupAssigned(int teacherId);
        Task<RollCallViewModel> GetListStudentForRollCall(int teacherId, int groupId);
        Task<ServiceResult> ActionAttendance(List<StudentsAttdanceDTOViewModel> attendanceData, int groupCourseid);
    }
}
