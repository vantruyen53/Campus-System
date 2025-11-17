using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.AccountUser;
using Microsoft.EntityFrameworkCore;

namespace Campus_System.Services.Implements
{
    public class AccountUserService : IAccountUserService
    {
        private readonly ApplicationDBContext _dbContext;
        public AccountUserService(ApplicationDBContext dbContext) { _dbContext = dbContext; }
        public async Task<List<AccountUserViewModel>> GetAllAccountStudent(AccountUserViewModel accStudentViewModel)
        {
            var query = _dbContext.Students.AsNoTracking();

            if (accStudentViewModel.IsConfirmmed.HasValue)
                query = query.Where(i => i.IsConfirmed == accStudentViewModel.IsConfirmmed);

            if (accStudentViewModel.IsActive.HasValue)
                query = query.Where(i => i.IsActive == accStudentViewModel.IsActive);

            var listAccountStudent = await query.Select(a => new AccountUserViewModel
            {
                UserId = a.UserId,
                StudentCode = a.StudentCode,
                Email = a.Email,
                IsConfirmmed = a.IsConfirmed,
                IsActive = a.IsActive
            }).ToListAsync();

            return listAccountStudent;
        }

        public async Task<List<AccountUserViewModel>> GetAllAccountTeacher (AccountUserViewModel accTeacherViewModel)
        {
            var query = _dbContext.Teacher.AsNoTracking();

            if(accTeacherViewModel.IsConfirmmed.HasValue)
                query = query.Where(i => i.IsConfirmed == accTeacherViewModel.IsConfirmmed);
            if (accTeacherViewModel.IsActive.HasValue)
                query = query.Where(i => i.IsActive == accTeacherViewModel.IsActive);

            var listAccountTeacher = await query.Select(a => new AccountUserViewModel 
            {
                UserId = a.UserId,
                TecherCode = a.TeacherCode,
                Email = a.Email,
                IsConfirmmed = a.IsConfirmed,
                IsActive = a.IsActive
            }).ToListAsync();

            return listAccountTeacher;
        }

        public async Task<ServiceResult> UpdateAccountStatus(AccountUserViewModel accIsActived)
        {
            var getAccount = await _dbContext.User
                .FirstOrDefaultAsync(e => e.UserId == accIsActived.UserId);

            if (getAccount == null)
                return new ServiceResult { Success = false, Message = "Account not found!" };

            getAccount.IsActive = accIsActived.IsActive ?? false;

            _dbContext.Update(getAccount);
            await _dbContext.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = $"Update Email status: {getAccount.Email} was successfully"
            };
        }
    }
}
