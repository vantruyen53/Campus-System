using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Course;
using Campus_System.ViewModels.Groups;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
namespace Campus_System.Services.Implements
{
    public class GroupsService : IGroupsService
    {
        private readonly ApplicationDBContext _dbContext;
        public GroupsService(ApplicationDBContext dbContext) { _dbContext = dbContext; }

        public async Task<IEnumerable<ApplicationMajor>> GetAllMajor()
        {
            return await _dbContext.Majors.OrderBy(m => m.MajorName).ToListAsync();
        }
        public async Task<IEnumerable<CreateGroupsViewModel>> GetGroupsAsync()
        {
            var query = _dbContext.Group.AsNoTracking();
            return await query.Include(m => m.Major)
                .Select(g => new CreateGroupsViewModel
                {
                    Id = g.Id,                                                                                          
                    GroupCode = g.Name,
                    MajorName = g.Major.MajorName,
                    StartYear = g.StartYear,
                    EndYear = g.EndYear
                }).ToListAsync();
        }

        public async Task<ServiceResult> CreateNewGroupAsync(CreateGroupsViewModel groupViewModel)
        {
            var stratery = _dbContext.Database.CreateExecutionStrategy();
            return await stratery.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();

                if (await _dbContext.Group.AnyAsync(g => g.Name == groupViewModel.GroupCode))
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Group {groupViewModel.GroupCode} already exists!"
                    };
                if (groupViewModel.MajorId == null)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Please select a major"
                    };
                }
                try
                {
                    var group = new ApplicationGroup
                    {
                        Name = groupViewModel.GroupCode,
                        MajorId = groupViewModel.MajorId,
                        StartYear = groupViewModel.StartYear,
                        EndYear = groupViewModel.EndYear
                    };

                    await _dbContext.Group.AddAsync(group);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResult
                    {
                        Success = true,
                        Message = "Create New Group Was Successfully"
                    };
                }
                catch (Exception ex)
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



        public async Task<GroupAddNewMemberViewModel> GetCourseAndTeacher(int GroupId)
        {
            //Get group and major infor by group id
            var group = await _dbContext.Group
                .Include(g => g.Major)
                .FirstOrDefaultAsync(g => g.Id == GroupId);

            if (group == null)
                throw new Exception($"Group with ID {GroupId} not found =======================================");

            if (group.Major == null)
                throw new Exception($"Major not found for Group {GroupId}");

            //get courses list of this major of this group
            var Courses = await _dbContext.Course
                .Where(c => c.MajorId == group.MajorId)
                .Select(c => new CourseViewModel
                {
                    CourseId = c.Id,
                    CourseName = c.Name,
                    CourseDescription = c.Description
                })
                .OrderBy(c => c.CourseName)
                .ToListAsync();

            // Get teacher list of major for dropdown
            var teachers = await _dbContext.Teacher
               .Where(t => t.MajorId == group.MajorId)
               .OrderBy(t => t.FullName)
               .Select(t => new TeacherAssignedForCourseViewModel
               {
                   TeacherId = t.UserId,
                   TeacherName = t.FullName
               })
               .ToListAsync();

            // Get teacher assgined for a course of this group
            var assignedTeacher = await _dbContext.GroupCourses
                .Where(g => g.GroupId  == GroupId)
                .Include(gc => gc.Course)
                .Include(gc => gc.Teacher)
                .Select(gc => new AssignedCourseViewModel
                {
                    Id = gc.Id,
                    CourseId = gc.CourseId,
                    CourseName = gc.Course.Name != null ? gc.Course.Name : "Unknown",
                    TeacherId = gc.TeacherId,
                    TeacherName = gc.Teacher != null ? gc.Teacher.FullName : "Not assigned"
                })
                .ToListAsync();

            return new GroupAddNewMemberViewModel
            {
                GroupId = group.Id,
                GroupCode = group.Name,
                MajorName = group.Major.MajorName,
                Courses = Courses ?? new List<CourseViewModel>(),
                Teachers = teachers ?? new List<TeacherAssignedForCourseViewModel>(),
                AssignedCourses = assignedTeacher ?? new List<AssignedCourseViewModel>()
            };  
        }

        public async Task<ServiceResult> AddTeacherForGroupCourse(int groupId, int courseId, int teacherId)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    // Check if assignment already exists
                    var existingAssignment = await _dbContext.GroupCourses
                        .FirstOrDefaultAsync(gc => gc.GroupId == groupId && gc.CourseId == courseId);

                    if (existingAssignment != null)
                    {
                        existingAssignment.TeacherId = teacherId > 0 ? teacherId : null;
                        _dbContext.GroupCourses.Update(existingAssignment);
                        await _dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return new ServiceResult
                        {
                            Success = true,
                            Message = "Teacher updated successfully"
                        };
                    }
                    else
                    {
                        // Create new assignment
                        var groupCourse = new ApplicationGroupCourse
                        {
                            GroupId = groupId,
                            CourseId = courseId,
                            TeacherId = teacherId > 0 ? teacherId : null
                        };
                        await _dbContext.GroupCourses.AddAsync(groupCourse);
                        await _dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return new ServiceResult
                        {
                            Success = true,
                            Message = "Teacher assigned successfully"
                        };
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Failed to assign teacher: {ex.Message}"
                    };
                }
            });
        }
    }
}
