using Campus_System.Models;
using Campus_System.ViewModels.Major;
using Campus_System.ViewModels.Course;

namespace Campus_System.Services.Interfaces
{
    public interface IMajorService
    {
        Task<List<MajorViewModel>> GetAllMajor(MajorViewModel majorViewModel);
        Task<ServiceResult> CreateNewMajor(MajorViewModel majorViewModel);
        Task<MajorViewModel> GetAllCoursesOfMajor(MajorViewModel majorViewModel, int MajorId);
        Task<ServiceResult> UpdateMajor(MajorViewModel majorViewModel);
    }
}
