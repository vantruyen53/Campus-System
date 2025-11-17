using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.AccountUser;

namespace Campus_System.Controllers
{
    [Authorize(Roles ="Admin")]
    public class AccountUSerController : Controller
    {
        private readonly IAccountUserService _accountUserService;

        public AccountUSerController(IAccountUserService accountUserService) { _accountUserService = accountUserService;}

        [HttpGet]
        public async Task<IActionResult> StudentAccount(AccountUserViewModel accStudentViewModel)
        {
            try
            {
                var listStudentAccount = await _accountUserService.GetAllAccountStudent(accStudentViewModel);
                return View(listStudentAccount);
            }
            catch
            {
                TempData["MessageType"] = "error";
                TempData["Message"]  = "We couldn’t load the account student right now. Please try again.";
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> TeacherAccount (AccountUserViewModel accTeacherViewModel)
        {
            try
            {
                var listTeacherAccount = await _accountUserService.GetAllAccountTeacher(accTeacherViewModel);
                return View(listTeacherAccount);
            }
            catch
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "We couldn’t load the account teacher right now. Please try again.";
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAccountIsActived(AccountUserViewModel accIsActived)
        {
            try
            {
                var result = await _accountUserService.UpdateAccountStatus(accIsActived);

                if(result.Success)
                {
                    TempData["MessageType"] = "success";
                    TempData["Message"] = result.Message;
                    return RedirectToAction(nameof(StudentAccount));
                }
                else
                {
                    TempData["MessageType"] = "error";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("AddNewStudent");
                }
            }
            catch
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "There are some errors when update. Please try later!";
                return View();
            }
        }
    }
}
