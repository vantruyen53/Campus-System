using Campus_System.Models;
using Campus_System.ViewModels.FeedBack;

namespace Campus_System.Services.Interfaces
{
    public interface IFeedBackService
    {
        Task<List<FeedBackVIewModel>> GetAllFeedBack(FeedBackFilterViewModel filterViewModel);
        Task<ServiceResult> CreateFeedBackAsync(FeedBackVIewModel feedBackVIewModel, int studentId);
        Task<StudentFeedBackViewModel> GetStudentFeedbackAsync(int studentId);
    }
}
