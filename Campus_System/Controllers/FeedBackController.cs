using Campus_System.Services.Implements;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.FeedBack;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
   
    public class FeedBackController : Controller
    {
        public readonly IFeedBackService _feedBackService;
        public FeedBackController(IFeedBackService feedBackService) { _feedBackService = feedBackService; }


        public async Task<IActionResult> Author()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role == "Student")
                return RedirectToAction("FeedBack");
            else if (role == "Admin" || role == "Teacher")
                return RedirectToAction("Index");

            return RedirectToAction("Login", "Account");
        }

        [Authorize(Roles = "Student")]
        [HttpGet]
        public async Task<IActionResult> FeedBack()
        {
            var studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var listFeedBack = await _feedBackService.GetStudentFeedbackAsync(studentId);
            return View(listFeedBack);
        }

        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<IActionResult> CreateFeedBack(FeedBackVIewModel feedBackVIewModel)
        {
            var studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var result = await _feedBackService.CreateFeedBackAsync(feedBackVIewModel, studentId);
                if (!result.Success)
                {
                    TempData["MessageType"] = "error";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("FeedBack");
                }
                TempData["MessageType"] = "success";
                TempData["Message"] = result.Message;
                return RedirectToAction("FeedBack");
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = $"Faild: {ex}";
                return RedirectToAction("FeedBack");
            }
        }




        [Authorize(Roles = "Admin, Teacher")]
        [HttpGet]
        public async Task<IActionResult> Index(FeedBackFilterViewModel filterViewModel)
        {
             List<FeedBackVIewModel> listFeedBack = new();

            try
            {
                listFeedBack = await _feedBackService.GetAllFeedBack(filterViewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(new List<FeedBackVIewModel>());
            }

            if (!listFeedBack.Any())
                return View(new List<FeedBackVIewModel>());

            return View(listFeedBack);
        }
    }
}
