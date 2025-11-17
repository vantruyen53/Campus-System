using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.UpdateUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UpdateController : Controller
    {

        private readonly ILogger<UpdateController> _logger;
        private readonly IUpdateService _updateService;
        public UpdateController(IUpdateService updateInformation, ILogger<UpdateController> logger)
        {
            _logger = logger;
            _updateService = updateInformation;
        }


        //Dùng để lấy giao diện khi truy cập vào và lấy thông tin khi nhập studentcode
        [HttpGet]
        public async Task<IActionResult> UpdateStudent(string studentCode)
        {
            var emptyData = await _updateService.GetEmptyUpdateModel();
            if (!Request.Query.ContainsKey("studentCode")) return View(emptyData);

            if (string.IsNullOrWhiteSpace(studentCode))
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "Please enter correct student code to update!";
                return View(emptyData);
            }
            var result = await _updateService.GetStudentForEditAsync(studentCode);

            if (result == null)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "This student dont't existsed!";
                return View(emptyData);
            }

            TempData["MessageType"] = "success";
            TempData["Message"] = "Student found successfully";
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateTeacher(string teacherCode)
        {
            var emptyModel = new GetTeacherForUpdate
            {
                Majors = await _updateService.GetAllMajorsAsync()
            };
            if (!Request.Query.ContainsKey("teacherCode")) return View(emptyModel);


            if (string.IsNullOrWhiteSpace(teacherCode))
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "Please enter teacher code to update!";
                return View(emptyModel);
            }

            var result = await _updateService.GetTeacherForEditAsync(teacherCode);
            if (result == null)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "This teacher dont't existsed!";
                return View(emptyModel);
            }
            TempData["MessageType"] = "success";
            TempData["Message"] = "Teacher found successfully";
            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActionUpdateStudent(GetStudentForUpdate studentForUpdate)
        {
            try
            {
                var result = await _updateService.UpdateStudentInforAsync(studentForUpdate);
                if (result.Success)
                {
                    TempData["MessageTypee"] = "success";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("UpdateStudent");
                }
                else
                {
                    TempData["MessageTypee"] = "error";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("UpdateStudent");
                }
            }
            catch
            {
                TempData["MessageTypee"] = "error";
                TempData["Message"] = "Something wrong. Please try again!";
                return RedirectToAction("UpdateStudent");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActionUpdateTeacher(GetTeacherForUpdate teacherForUpdate)
        {
            try
            {
                var result = await _updateService.UpdateTeacherInforAsync(teacherForUpdate);
                if (result.Success)
                {
                    TempData["MessageTypee"] = "success";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("UpdateTeacher");
                }
                else
                {
                    TempData["MessageTypee"] = "error";
                    TempData["Message"] = result.Message;
                    return RedirectToAction("UpdateTeacher");
                }
            }
            catch
            {
                TempData["MessageTypee"] = "error";
                TempData["Message"] = "Something wrong. Please try again!";
                return RedirectToAction("UpdateTeacher");
            }
        }
    }
}
