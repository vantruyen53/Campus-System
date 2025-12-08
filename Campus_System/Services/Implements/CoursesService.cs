using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Course;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Campus_System.Services.Implements
{
    public class CoursesService : ICoursesService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ICoursesService _coursesService;

        public CoursesService(ApplicationDBContext dbContext) { _dbContext = dbContext; }

        public async Task<IEnumerable<ApplicationMajor>> GetAllMajor()
        {
            return await _dbContext.Majors.OrderBy(m => m.MajorName).ToListAsync();
        }
        public async Task<ServiceResult> CreateNewCourse(CourseViewModel courseViewModel)
        {
            //Implement a database transaction that can automatically retry multiple times if a temporary error is encountered.
            var stratery = _dbContext.Database.CreateExecutionStrategy();
            return await stratery.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();

                //Check if major of course is null while create new course?
                if(courseViewModel.MajorId == null)
                    {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Please select a major"
                    };
                }
                //Check if couse already exitst while user create new course
                if (await _dbContext.Course.AnyAsync(c => c.Name == courseViewModel.CourseName))
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Course {courseViewModel.CourseName} already exists"
                    };
                }
                //Catch exception error
                try
                {

                    //Create new couse
                    var course = new ApplicationCourse
                    {
                        Name = courseViewModel.CourseName,
                        Description = courseViewModel.CourseDescription,
                        MajorId = courseViewModel.MajorId,
                    };

                    //Save into database
                    await _dbContext.Course.AddAsync(course);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // Return result of process 
                    return new ServiceResult
                    {
                        Success = true,
                        Message = $"Course {courseViewModel.CourseName} added successfully"
                    };
                }
                catch(Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Failed to create Course: {ex.Message}"
                    };
                }
            });
        }
        public async Task<List<CourseViewModel>> GetAllCourses()
        {
            var query =  _dbContext.Course.AsNoTracking();
            var coursesList = await query
                .Include(m => m.Major)
                .Select( c => new CourseViewModel
                {
                    CourseId = c.Id,
                    CourseName = c.Name,
                    CourseDescription = c.Description,
                    MajorName = c.Major.MajorName
                }).ToListAsync();
            return coursesList;
        }

        public async Task<List<CourseViewModel>> GetMyCourses(int UserID)
        {
            var StudentMajorId =await _dbContext.Students.Where(u => u.UserId == UserID)
                .Select(m => m.MajorId).FirstOrDefaultAsync();

            var TeacherMajorId = await _dbContext.Teacher.Where(u => u.UserId == UserID)
                .Select(m => m.MajorId).FirstOrDefaultAsync();

            return await _dbContext.Course.AsNoTracking()
                .Include(m => m.Major)
                .Where(m => m.MajorId == StudentMajorId || m.MajorId == TeacherMajorId)
                .Select(c => new CourseViewModel
                {
                    CourseName = c.Name,
                    CourseDescription = c.Description,
                    MajorName = c.Major.MajorName
                }).ToListAsync();
        }
    }
}
