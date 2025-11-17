using Campus_System.Services.Implements;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Course;
using Campus_System.ViewModels.Major;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
    [Authorize]
    public class CoursesController : Controller
    {
        private readonly ILogger<CoursesController> _logger;
        private readonly ICoursesService _course;

        public CoursesController(ICoursesService courses, ILogger<CoursesController> logger)
        {
            _course = courses;
            _logger = logger;
        }

        public async Task<IActionResult> Author()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (role == "Student" || role == "Teacher")
                return RedirectToAction("MyCourse");
            else if (role == "Admin")
                return RedirectToAction("Courses");

            return RedirectToAction("Login", "Account");
        }

        //+++++++++++++++++++++++++++++++++++++++++++ STUDENT +++++++++++++++++++++++++++++++++++++++++++++++++++++
        [Authorize(Roles = "Student, Teacher")]
        [HttpGet]
        public async Task<IActionResult> MyCourse()
        {
            try
            {
                var UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var courses = await _course.GetMyCourses(UserId);
                return View(courses);
            }
            catch
            {
                return View(new List<CourseViewModel>());
            }
        }


        //+++++++++++++++++++++++++++++++++++++++++++ ADMIN +++++++++++++++++++++++++++++++++++++++++++++++++++++
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNewCourse (CourseViewModel courseViewModel)
        {
            _logger.LogInformation("=== AddNewMajor POST called ===");
            _logger.LogInformation($"MajorName: {courseViewModel.MajorName}");

            if (!ModelState.IsValid)
            {
                var model = new CourseManagementViewModel
                {
                    Courses = await _course.GetAllCourses(),
                    Majors = await _course.GetAllMajor()
                };
                TempData["Message"] = "Please fix the errors below.";
                TempData["MessageType"] = "error";
                return View("Courses", model);
            }
            try
            {

                var result = await _course.CreateNewCourse(courseViewModel);

                if (result.Success)
                {
                    TempData["MessageType"] = result.Success ? "success" : "error";
                    TempData["Message"] = result.Message;
                    _logger.LogInformation("=== AddNewMajor done ===");

                    return RedirectToAction(nameof(Courses));
                }
                else
                {
                    _logger.LogWarning($"Failed to create course: {result.Message}");
                    TempData["MessageType"] = result.Success ? "success" : "error";
                    TempData["Message"] = "There are something wrong! Please check again";
                    var model = new CourseManagementViewModel
                    {
                        Courses = await _course.GetAllCourses(),
                        Majors = await _course.GetAllMajor()
                    };
                    return View("Courses", model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error creating user {courseViewModel.MajorName}");
                TempData["Message"] = "An unexpected error occurred while creating the user.";
                TempData["MessageType"] = "error";

                var allMajors = await _course.GetAllCourses();
                return View("Major", allMajors);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Courses()
        {
            try
            {
                var model = new CourseManagementViewModel
                {
                    Courses = await _course.GetAllCourses(),
                    Majors = await _course.GetAllMajor()
                };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading users list.");
                TempData["Message"] = "We couldn’t load the majors right now. Please try again.";
                TempData["MessageType"] = "error";
                return View();
            }
        }
    }
}
