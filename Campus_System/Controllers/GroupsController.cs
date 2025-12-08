using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Course;
using Campus_System.ViewModels.Groups;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Campus_System.Controllers
{
    [Authorize(Roles ="Admin")]
    public class GroupsController : Controller
    {
        private readonly IGroupsService _groupsService;
        private readonly ILogger<GroupsController> _logger;
        public GroupsController(IGroupsService groupsService, ILogger<GroupsController> logger) 
        { 
            _groupsService = groupsService; 
            _logger = logger;
        }
        

        //Get list groups majord for drop down
        [HttpGet]
        public async Task<IActionResult> Groups()
        {
            try
            {
                var model = new GroupsViewModel()
                {
                    Groups = await _groupsService.GetGroupsAsync(),
                    Majors = await _groupsService.GetAllMajor()
                };
                return View(model);
            }
            catch
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "We can't load list group. Please try later!";
                return View();
            }
        }

        // Create New group
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNewGroup(CreateGroupsViewModel createGroupsViewModel)
        {
            var model = new GroupsViewModel()
            {
                Groups = await _groupsService.GetGroupsAsync(),
                Majors = await _groupsService.GetAllMajor()
            };
            if (!ModelState.IsValid)
            {
                TempData["Message"] = $"Group code: {createGroupsViewModel.GroupCode} - Major Id: {createGroupsViewModel.MajorId}" +
                    $" - Major Name: {createGroupsViewModel.MajorName} - Start year: {createGroupsViewModel.StartYear} - End Year: {createGroupsViewModel.EndYear}";
                TempData["MessageType"] = "error";
                return RedirectToAction("Groups");
            }
            try
            {
                var result = await _groupsService.CreateNewGroupAsync(createGroupsViewModel);
                if (result.Success)
                {
                    TempData["MessageType"] = "success";
                    TempData["Message"] = result.Message;

                    return RedirectToAction("Groups");
                }
                else
                {
                    TempData["MessageType"] = result.Success;
                    TempData["Message"] = result.Message;
                    return RedirectToAction("Groups");
                }
            }
            catch
            {
                TempData["MessageType"] = "error";
                TempData["Message"] = "We can't load list group. Please try later!";
                return RedirectToAction("Groups");
            }
        }

        //Get view and list of course and teacher for dropdown
        [HttpGet]
        public async Task<IActionResult> AddMember(int GroupId)
        {
            try
            {
                var result = await _groupsService.GetCourseAndTeacher(GroupId);
                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching major details. Major: {MajorId} =======================================\");", GroupId );
                TempData["MessageType"] = "error";
                TempData["Message"] = "An error occurred while loading data";
                return View("Groups");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActionAddMember(int groupId, int courseId, int teacherId)
        {
            try
            {
                var result = await _groupsService.AddTeacherForGroupCourse(groupId, courseId, teacherId);

                TempData["MessageType"] = result.Success ? "success" : "error";
                TempData["Message"] = result.Message;

                return RedirectToAction("AddMember", new { GroupId = groupId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding teacher. GroupId: {GroupId}, CourseId: {CourseId}", groupId, courseId);
                TempData["MessageType"] = "error";
                TempData["Message"] = "An error occurred. Please try again.";
                return RedirectToAction("AddMember", new { GroupId = groupId });
            }
        }
    }
}
