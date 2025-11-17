using Campus_System.Models;
using Campus_System.ViewModels.AccountUser;

namespace Campus_System.Services.Interfaces
{
    public interface IAccountUserService
    {
        Task<List<AccountUserViewModel>> GetAllAccountStudent(AccountUserViewModel accUserViewModel);
        Task<List<AccountUserViewModel>> GetAllAccountTeacher(AccountUserViewModel accUserViewModel);
        Task<ServiceResult> UpdateAccountStatus(AccountUserViewModel accUserViewModel);
    }
}
