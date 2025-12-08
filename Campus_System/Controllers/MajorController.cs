using Campus_System.Data;
using Campus_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Campus_System.ViewModels.Major;
using Campus_System.ViewModels.Course;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MajorController : Controller
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<MajorController> _logger;
        private readonly IMajorService _majorService;

        public MajorController(ApplicationDBContext dbContext, ILogger<MajorController> logger, IMajorService majorService)
        {
            _dbContext = dbContext;
            _logger = logger;
            _majorService = majorService;
        }


        [HttpGet]
        public async Task<IActionResult> Major(MajorViewModel majorViewModel)
        {
            try
            {
                var result = await _majorService.GetAllMajor(majorViewModel);
                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading users list.");
                TempData["Message"] = "We couldn’t load the majors right now. Please try again.";
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNewMajor(MajorViewModel majorViewModel)
        {
            _logger.LogInformation("=== AddNewMajor POST called ===");
            _logger.LogInformation($"MajorName: {majorViewModel.MajorName}");
            try
            {
                var result = await _majorService.CreateNewMajor(majorViewModel);

                if (!ModelState.IsValid)
                {
                    TempData["Message"] = result.Message;
                    TempData["MessageType"] = "error";
                    return RedirectToAction(nameof(Major), majorViewModel);
                }

                if (result.Success)
                {
                    TempData["MessageType"] = "success";
                    TempData["Message"] = $"Major '{majorViewModel.MajorName}' was created successfully.";


                    _logger.LogInformation("=== AddNewMajor done ===");

                    return RedirectToAction(nameof(Major));


                }
                else
                {
                    var allMajors = await _majorService.GetAllMajor(new MajorViewModel());
                    TempData["Message"] = result.Message; // "Major already exists"
                    TempData["MessageType"] = "error";
                    _logger.LogWarning($"AddNewMajor failed: {result.Message}");
                    return View("Major", allMajors);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error creating user {majorViewModel.MajorName}");
                TempData["Message"] = "An unexpected error occurred while creating the user.";

                var allMajors = await _majorService.GetAllMajor(new MajorViewModel());
                return View("Major", allMajors);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CoursesofMajor(MajorViewModel majorViewModel, int MajorId)
        {
            try
            {
                var reuslt = await _majorService.GetAllCoursesOfMajor(majorViewModel, MajorId);
                if (reuslt == null) return NotFound();
                return View(reuslt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching major details. Major: {MajorId}", MajorId);
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMajor([FromBody] MajorViewModel majorViewModel)
        {
            try
            {
                var result = await _majorService.UpdateMajor(majorViewModel);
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
                    message = "Update Major successffly"
                });
            }
            catch(Exception ex)
            {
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
