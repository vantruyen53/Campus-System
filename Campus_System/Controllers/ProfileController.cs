using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace Campus_System.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ILogger<ProfileController> _logger;
        private readonly ApplicationDBContext _dbContext;
        private readonly IUserProfileService _profileService;
        public ProfileController(ILogger<ProfileController> logger, ApplicationDBContext dBContext, IUserProfileService profileService)
        {
            _logger = logger;
            _dbContext = dBContext;
            _profileService = profileService;
        }

        public async Task<IActionResult> Index()
        {
            var role  = User.FindFirstValue(ClaimTypes.Role);

            if (role == "Student")
                return RedirectToAction("StudentProfile");
            else if (role == "Teacher")
                return RedirectToAction("TeacherProfile");
            else if (role == "Admin")
                return RedirectToAction("StudentProfileManagement");

            return RedirectToAction("Login", "Account");
        }


        [HttpGet]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var studentProfile = await _profileService.GetStudentProfileAsync(userId);

                if (studentProfile == null)
                {
                    TempData["notfound"]="The requested user was not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(studentProfile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading details for user ");
                TempData["notfound"] = "We couldn’t load the user details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> TeacherProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var teacherProfile = await _profileService.GetTeacherProfileAsync(userId);

                if (teacherProfile == null)
                {
                    TempData["notfound"] = "The requested user was not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(teacherProfile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading details for user ");
                TempData["notfound"] = "We couldn’t load the user details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }



        //+++++++++++++++++++++++++++++++++++++++++++ STUDENT MANAGEMENT +++++++++++++++++++++++++++++++++++++++++++++++++++++
       
      
        //Get list class and major
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNewStudent()
        {
            var (majors, groups) = await _profileService.GetAllGroupAndMajor();
            var model = new StudentDetailsViewModel
            {
                Majors = majors,
                Groups = groups
            };
            return View(model);
        }

        //Add new student
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNewStudent(StudentDetailsViewModel studentViewModel)
        {
            var result = await _profileService.CreateStudentAsync(studentViewModel);
            if (!ModelState.IsValid)
            {
                TempData["MessageType"] = result.Message;
                TempData["Message"] =result.Message;
                _logger.LogError($"+++++++++++++++++++++++++++++++++++++++++++++{DateTime.Now}++++++++++++++++++++++++++++++++++++++++++++++++");
                return RedirectToAction("AddNewStudent");
            }
            try
            {
                if (result.Success)
                {
                    TempData["MessageType"] = "success";
                    TempData["Messgage"] = $"User '{studentViewModel.StudentName}' was created successfully.";
                    return RedirectToAction(nameof(AddNewStudent));
                }
                else
                {
                    TempData["MessageType"] = "error";
                    TempData["Messgage"] = result.Message;
                    return RedirectToAction("AddNewStudent");
                }

            }
            catch (DbUpdateException dbx)
            {
                TempData["MessageType"] = "error";
                _logger.LogError(dbx, $"DB error while creating user {studentViewModel.StudentName}");
                TempData["Messgage"] = "We couldn’t create the user due to a database error. Please try again.";
                return RedirectToAction("AddNewStudent");
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = "error";
                _logger.LogError(ex, $"Unexpected error creating user {studentViewModel.StudentName}");
                TempData["Messgage"] = "An unexpected error occurred while creating the user.";
                return RedirectToAction("AddNewStudent");
            }
        }

        //Get teachers list
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> StudentProfileManagement(UserListFilterViewModel filter)
        {
            try
            {
                var listStudent = await _profileService.GetListStudentsAsync(filter);
                ViewBag.Filter = filter;
                return View(listStudent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading users list.");
                ViewBag.Error = "We couldn’t load the users right now. Please try again.";
                return View();
            }
        }




        //+++++++++++++++++++++++++++++++++++++++++++ TEACHER MANAGEMENT +++++++++++++++++++++++++++++++++++++++++++++++++++++

        //Get list Majors of teacher
        [HttpGet]
        public async Task<IActionResult> AddNewTeacher()
        {
            try
            {
                var model = new TeacherDetailViewModel
                {
                    Majors = await _profileService.GetAllMajorsAsync()
                };
                if (model.Majors == null)
                {
                    TempData["MessageType"] = "error";
                    TempData["Message"] = "Can't get Majors list";
                    return View();
                }
                return View(model);
            }
            catch(Exception ex)
            {
                TempData["MeaageType"] = "error";
                TempData["Message"] = $"Fail to load this page: {ex}";
                _logger.LogError("============================================================================================" +
                    "Error ============================================================================================");
                return View();
            }
        }

        //Add new teacher
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNewTeacher(TeacherDetailViewModel teacherViewModel)
        {

            var result = await _profileService.CreateTeacherAsync(teacherViewModel);

            if (!ModelState.IsValid)
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = result.Message;
                _logger.LogError($"+++++++++++++++++++++++++++++++++++++++++++++ Error: Can't add new teacher at {DateTime.Now}++++++++++++++++++++++++++++++++++++++++++++++++");
                return RedirectToAction("AddNewTeacher");
            }
            try
            {
                if (result.Success)
                {
                    TempData["MessageType"] = "success";
                    TempData["Messgage"] = $"User '{teacherViewModel.TeacherName}' was created successfully.";
                    return RedirectToAction(nameof(AddNewTeacher));
                }
                else
                {
                    TempData["MessageType"] = "error";
                    TempData["Messgage"] = result.Message;
                    return RedirectToAction("AddNewTeacher");
                }

            }
            catch (DbUpdateException dbx)
            {
                TempData["MessageType"] = "error";
                _logger.LogError(dbx, $"DB error while creating user {teacherViewModel.TeacherName}");
                TempData["Messgage"] = "We couldn’t create the user due to a database error. Please try again.";
                return RedirectToAction("AddNewTeacher");
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = "error";
                _logger.LogError(ex, $"Unexpected error creating user {teacherViewModel.TeacherName}");
                TempData["Messgage"] = "An unexpected error occurred while creating the user.";
                return RedirectToAction("AddNewTeacher");
            }
        }

        //Get teachers list
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TeacherProfileManagement(UserListFilterViewModel filter)
        {
            try
            {
                var listTeacher = await _profileService.GetListTeachersAsync(filter);
                ViewBag.Filter = filter;
                return View(listTeacher);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading users list.");
                ViewBag.Error = "We couldn’t load the users right now. Please try again.";
                return View();
            }
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
