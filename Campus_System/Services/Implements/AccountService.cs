using Campus_System.Controllers;
using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.UserModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Account;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Campus_System.Services.Implements
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDBContext _context;

        public AccountService(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<ServiceResult> RegisterAsync(RegisterViewModel reg_viewModel)
        {
            // Lỗi: AnyAsync trả về bool, không phải object
            var getUserInfor = await _context.User
                .FirstOrDefaultAsync(u => u.Email == reg_viewModel.Email && u.FullName == reg_viewModel.Fullname);

            if (getUserInfor == null)
                return new ServiceResult { Success = false, Message = "Email or Full Name is not exists in system" };

            if (getUserInfor.IsConfirmed)
                return new ServiceResult { Success = false, Message = $"Email {reg_viewModel.Email} has already been registered" };

            // Update thông tin user đã tồn tại, KHÔNG tạo mới
            PasswordHasher.CreatePasswordHash(reg_viewModel.Password, out byte[] passwordHash, out byte[] passwordSalt);

            getUserInfor.PasswordHash = passwordHash;
            getUserInfor.PasswordSalt = passwordSalt;
            getUserInfor.IsConfirmed = true;
            getUserInfor.IsActive = true; // Cho phép đăng nhập
            getUserInfor.CreatedOn = DateTime.Now;

            // Update, không Add
            _context.User.Update(getUserInfor);
            await _context.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Registration successful!" };
        }

        public async Task<ServiceResult> LoginAsync(LoginViewModel log_viewModel)
        {
            var getUser = await _context.User.FirstOrDefaultAsync(u => u.Email == log_viewModel.Email);
            if (getUser == null)
                return new ServiceResult { Success = false, Message = "Email does not exist!" };

            if (!getUser.IsConfirmed)
                return new ServiceResult { Success = false, Message = "Account has not been verified. Please check your email to confirm your account!" };

            if (getUser.IsActive == false)
                return new ServiceResult { Success = false, Message = "Your account has been locked. Please contact administrator!" };

            if (getUser.PasswordHash == null || getUser.PasswordSalt == null)
                return new ServiceResult { Success = false, Message = "Account error. Please contact administrator!" };

            if (!PasswordHasher.VerifyPasswordHash(log_viewModel.Password, getUser.PasswordHash, getUser.PasswordSalt))
                return new ServiceResult { Success = false, Message = "Incorrect password!" };

            getUser.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = "Login successful!",
                Role = getUser.UserRole,
                UserId = getUser.UserId
            };
        }
    }
}
