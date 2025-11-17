using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.RollCall;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
    [Authorize(Roles ="Teacher")]
    public class RollCallController : Controller
    {
        public readonly ILogger<RollCallController> _logger;
        public readonly IRollCallService _rollCallService;
        public RollCallController(ILogger<RollCallController> logger, IRollCallService rollCallService)
        {
            _logger = logger;
            _rollCallService = rollCallService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int groupId)
        {
            try
            {
                var teacherId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var groupAssigned = await _rollCallService.GetGroupAssigned(teacherId);

                if(groupAssigned == null)
                {
                    var emptyModel = new RollCallViewModel();
                    ModelState.AddModelError("", "Chưa có group được thêm vào");
                    return View(emptyModel);
                }

                if (!Request.Query.ContainsKey("groupId"))
                    return View(groupAssigned); 

                var listStudent = await _rollCallService.GetListStudentForRollCall(teacherId, groupId);
                if (listStudent == null)
                {
                    TempData["MessageType"] = "error";
                    TempData["Message"] = "This teacher dont't existsed!";
                    return View(groupAssigned);
                }
                return View(listStudent);
            }
            catch (Exception ex)
            {
                var emptyModel = new RollCallViewModel();
                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
                return View(emptyModel);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActionRollCall(int GroupCourseId, [FromBody] List<StudentsAttdanceDTOViewModel> attendanceData)
        {
            _logger.LogInformation($"===== Nhận được GroupCourseId: {GroupCourseId}");
            _logger.LogInformation($"===== Số lượng học sinh: {attendanceData?.Count ?? 0}");

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data!"
                });
            }
            try
            {
                var result = await _rollCallService.ActionAttendance(attendanceData, GroupCourseId);
                if (!result.Success)
                {   
                    TempData["MessageType"] = "error";
                    TempData["Message"] = result.Message;
                    return Json(new
                    {
                        success = result.Success,
                        message = result.Message
                    });
                }

                TempData["MessageType"] = result.Success;
                TempData["Message"] = result.Message;
                return Json(new
                {
                    success = true,
                    message = "Attendance was successffly"
                });
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "=======================================================================================" +
                    "Error in ActionRollCall =======================================================================================");
                ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra: " + ex.Message
                });
            }
        }
    }
}
