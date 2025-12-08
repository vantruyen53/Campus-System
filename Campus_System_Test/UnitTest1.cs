using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Campus_System.Services.Implements;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Account;
using Campus_System.ViewModels.Course;
using Campus_System.ViewModels.FeedBack;
using Campus_System.ViewModels.Schedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Campus_System_Test
{
    public class UnitTest1
    {
        private readonly IAccountService _accountService;
        private readonly IUserProfileService _userProfileService;
        private readonly ILogger<ScheduleService> _logger;

        private static readonly DbContextOptions<ApplicationDBContext> _options =
        new DbContextOptionsBuilder<ApplicationDBContext>()
        .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=CampusSystem;Integrated Security=True;TrustServerCertificate=True")
        .Options;

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsSuccess()
        {

            var loginViewModel = new LoginViewModel
            {
                Email = "nguyenvantruyen@gmail.com",
                Password = "nguyenvantruyen"
            };

            var result = await _accountService.LoginAsync(loginViewModel);

            Assert.True(result.Success);
            Assert.Equal("Login successful!", result.Message);
            Assert.Equal("Student", result.Role);
        }

        [Fact]
        public async Task AuthenticateCredentials_InvalidEmail_ReturnsFalse()
        {
            var loginViewModel = new LoginViewModel
            {
                Email = "wronglogin@gmail.com",
                Password = "test123"
            };

            var result = await _accountService.LoginAsync(loginViewModel);

            Assert.False(result.Success);
            Assert.Equal("Email does not exist!", result.Message);
        }


        [Fact]
        public async Task ViewProfile_ReturnsTrue()
        {
            var studentProfile = await _userProfileService.GetStudentProfileAsync(1);

            Assert.NotNull(studentProfile);
            Assert.Equal("Nguyen Van A", studentProfile.StudentName);
        }

        [Fact]
        public async Task ViewCourses_ValidStudent_ReturnsCourseList()
        {
            var dbContext = new ApplicationDBContext(_options);
            ICoursesService _coursesService = new CoursesService(dbContext);

            var listCourse = await _coursesService.GetAllCourses();

            Assert.NotNull(listCourse);
            Assert.True(listCourse.Count > 0);
        }

        [Fact]
        public async Task LoginTeacher_ValidCredentials_ReturnsTure()
        {
            var dbContext = new ApplicationDBContext(_options);
            IAccountService _profileService = new AccountService(dbContext);

            var techerTest = new LoginViewModel
            {
                Email = "tranbaochi@gmail.com",
                Password = "tranbaochi"
            };

            var result = await _profileService.LoginAsync(techerTest);

            Assert.NotNull(result);
            Assert.Equal("Login successful!", result.Message);
            Assert.Equal("Teacher", result.Role);

        }

        [Fact]
        public async Task ViewClass_ValidTeacher_RetureTrue()
        {
            var dbContext = new ApplicationDBContext(_options);
            IRollCallService _groupService = new RollCallService(dbContext);

            var result = await _groupService.GetGroupAssigned(10);

            Assert.NotNull(result);
        }

        [Fact]
        public async Task LoginAdmin_ValidCredentials_ReturnsTrue()
        {
            var dbContext = new ApplicationDBContext(_options);
            IAccountService _profileService = new AccountService(dbContext);

            var techerTest = new LoginViewModel
            {
                Email = "admin1@campus.com",
                Password = "admin1"
            };

            var result = await _profileService.LoginAsync(techerTest);

            Assert.NotNull(result);
            Assert.Equal("Login successful!", result.Message);
            Assert.Equal("Admin", result.Role);
        }

        [Fact]
        public async Task AddCouse_ValidCourse_ReturnsSuccess()
        {
            var dbContext = new ApplicationDBContext(_options);
            ICoursesService _profileService = new CoursesService(dbContext);

            var course = new CourseViewModel
            {
                CourseName ="Course test",
                CourseDescription = "Test add new course",
                MajorId = 1
            };

            var result = await _profileService.CreateNewCourse(course);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task ViewFeedback_ReturnsTrue()
        {
            var dbContext = new ApplicationDBContext(_options);
            IFeedBackService _profileService = new FeedBackService(dbContext);

            var filter = new FeedBackFilterViewModel
            {
                Category = null,
                Rating = null
            };
            var listFeedback = await _profileService.GetAllFeedBack(filter);

            Assert.NotNull(listFeedback);
            Assert.True(listFeedback.Count > 0);
        }
       
    }
  

}