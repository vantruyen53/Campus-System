using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.FeedBack;
using Campus_System.ViewModels.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
    [Authorize]
    public class ScheduleController : Controller
    {
        public readonly IScheduleService _scheduleService;
        public readonly ILogger<ScheduleController> _logger;
        public ScheduleController (IScheduleService scheduleService, ILogger<ScheduleController> logger)
        {
            _scheduleService = scheduleService;
            _logger = logger;
        }

        public async Task<IActionResult> Author()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (role == "Student")
                return RedirectToAction("StudentSchedule");
            else if (role == "Teacher")
                return RedirectToAction("TeacherSchedule");
            else if (role == "Admin")
                return RedirectToAction("Index");

            return RedirectToAction("Login", "Account");
        }


        //+++++++++++++++++++++++++++++++++++++++++++ STUDENT +++++++++++++++++++++++++++++++++++++++++++++++++++++
        [HttpGet]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentSchedule()
        {
            var studentid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var studentSchudelu = await _scheduleService.GetStudentSchedule(studentid);
                TempData["MessageType"] = "error";
                TempData["Message"] = studentSchudelu.Message;
                return View(studentSchudelu);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
                return View(new ScheduleViewModel());
            }
        }


        //+++++++++++++++++++++++++++++++++++++++++++ TEACHER +++++++++++++++++++++++++++++++++++++++++++++++++++++
        [HttpGet]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> TeacherSchedule()
        {
            var teacherId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var teacherSchedule = await _scheduleService.GetTeacherSchedule(teacherId);
                TempData["MessageType"] = "error";
                TempData["Message"] = teacherSchedule.Message;
                return View(teacherSchedule);
            }
            catch (Exception ex)
            {
                _logger.LogError($"======================================================================================== Failt to load techer page: {ex}========================================================================================");
                return View(new ScheduleViewModel());
            }
        }




        //+++++++++++++++++++++++++++++++++++++++++++ Admin +++++++++++++++++++++++++++++++++++++++++++++++++++++
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<SemesterViewModel> semesters = new();
            try
            {
                semesters = await _scheduleService.GetAllSemesters();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(new List<SemesterViewModel>());
            }

            return View(semesters);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNewSemestee(SemesterViewModel semesterViewModel)
        {
            try
            {
                var result = await _scheduleService.CreateNewSemesterAsync(semesterViewModel);
                if (result.Success)
                {
                    TempData["MessageType"] = "success";
                    TempData["Message"] = result.Message;

                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["MessageType"] = "eror";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = $"Faild to create new semester at {DateTime.UtcNow}: {ex}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> SetSchedule(int semesterId)
        {
            try
            {
                var schedule = await _scheduleService.GetScheduleManagementData(semesterId);
                return View(schedule);
            }
            catch(Exception ex)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = $"Failt to load Schedule: {ex}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(CreateScheduleViewModel model)
        {
            try
            {
                var result = await _scheduleService.CreateOrUpdateSchedule(model);
                TempData["MessageType"] = result.Success ? "success" : "error";
                TempData["Message"] = result.Message;
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "An error occurred. Please try again.";
            }

            return RedirectToAction("Index", new { semesterId = model.SemesterId });
        }
    }
}
