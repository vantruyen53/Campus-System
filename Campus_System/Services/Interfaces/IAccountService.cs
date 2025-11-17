using Campus_System.Models;
using Campus_System.Models.UserModels;
using Campus_System.ViewModels.Account;
using Campus_System.Models; 

namespace Campus_System.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ServiceResult> RegisterAsync(RegisterViewModel reg_viewModel);
        Task<ServiceResult> LoginAsync(LoginViewModel log_viewModel);
    }
}
