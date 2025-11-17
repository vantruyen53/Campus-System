using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Schedule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text.RegularExpressions;

namespace Campus_System.Services.Implements
{
    public class ScheduleService : IScheduleService
    {
        public readonly ApplicationDBContext _dbContext;
        private readonly ILogger<ScheduleService> _logger;
        public  ScheduleService(ApplicationDBContext dbContext, ILogger<ScheduleService> logger) 
        { 
            _dbContext = dbContext; 
            _logger = logger;
        }

        public async Task<List<SemesterViewModel>> GetAllSemesters()
        {
            try
            {
                var semesters =  await _dbContext.Semesters.AsNoTracking().Select(s => new SemesterViewModel
                {
                    SemesterId = s.SemesterId,
                    SemesterCode = s.SemesterName,
                    SchoolYear = s.SchoolYear,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate
                }).ToListAsync();

                if (!semesters.Any())
                    return new List<SemesterViewModel>();

                return semesters;
            }
            catch (Exception ex)
            {
                throw new Exception("Faild to load Semester: ", ex);
            }
        }

        public async Task<ServiceResult> CreateNewSemesterAsync(SemesterViewModel semesterViewModel)
        {
            var stratery = _dbContext.Database.CreateExecutionStrategy();
            return await stratery.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();

                if(await _dbContext.Semesters.AnyAsync(s => s.SemesterName == semesterViewModel.SemesterCode))
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Semester {semesterViewModel.SemesterCode} already exists!"
                    };
                }
                try
                {
                    var semester = new ApplicationSemester
                    {
                        SemesterName = semesterViewModel.SemesterCode,
                        SchoolYear = semesterViewModel.SchoolYear,
                        StartDate = semesterViewModel.StartDate,
                        EndDate = semesterViewModel.EndDate
                    };

                    await _dbContext.Semesters.AddAsync(semester);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResult
                    {
                        Success = true,
                        Message = $"Create Semester: {semesterViewModel.SemesterCode} was successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = ex.Message,
                    };
                }
            });
        }

        public async Task<ScheduleViewModel> GetScheduleManagementData(int semesterId)
        {
            try
            {
                var schedultRow = await _dbContext.GroupCourses
                    .Include(gc => gc.Course)
                    .Include(gc => gc.Group)
                    .Include(gc => gc.Teacher)
                    .Select(gc => new
                    {
                        gc.Id,
                        GroupName = gc.Group.Name,
                        CourseName = gc.Course.Name,
                        TeacherName = gc.Teacher.FullName != null ? gc.Teacher.FullName : "No teacher",
                        Schedule = _dbContext.Schedules.Where(s => s.GroupCourseId == gc.Id && s.SemesterId == semesterId)
                        .FirstOrDefault()
                    }).ToListAsync();

                var schedules = schedultRow.Select(s => new ScheduleRowViewModel
                {
                    GroupCourseId = s.Id,
                    GroupName = s.GroupName,
                    CourseName = s.CourseName,
                    TeacherName = s.TeacherName,
                    ScheduleId = s.Schedule?.Id,
                    DayOfWeek = s.Schedule?.DayOfWeek,
                    Room = s.Schedule?.Room,
                    TimeSlot = s.Schedule?.TimeSlot
                }).ToList();

                var semester = await _dbContext.Semesters.FindAsync(semesterId);

                return new ScheduleViewModel
                {
                    SemesterId = semesterId,
                    SemesterName = semester?.SemesterName,
                    Schedules = schedules,
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Failt to load Schedule");
            }
        }

        public async Task<ServiceResult> CreateOrUpdateSchedule(CreateScheduleViewModel model)
        {
            var stratery = _dbContext.Database.CreateExecutionStrategy();
            return await stratery.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    var existingSchedule = await _dbContext.Schedules
                    .FirstOrDefaultAsync(s => s.GroupCourseId == model.GroupCourseId && s.SemesterId == model.SemesterId);

                    if(existingSchedule != null)
                    {
                        existingSchedule.DayOfWeek = model.DayOfWeek;
                        existingSchedule.Room = model.Room;
                        existingSchedule.TimeSlot = model.TimeSlot;

                        _dbContext.Update(existingSchedule);
                        await _dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return new ServiceResult
                        {
                            Success = true,
                            Message = "Schedule updated successfully"
                        };
                    }
                    else
                    {
                        var schedule = new ApplicationSchedule
                        {
                            GroupCourseId = model.GroupCourseId,
                            SemesterId = model.SemesterId,
                            DayOfWeek = model.DayOfWeek,
                            Room = model.Room,
                            TimeSlot = model.TimeSlot,
                        };

                        await _dbContext.AddAsync(schedule);
                        await _dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return new ServiceResult
                        {
                            Success = true,
                            Message = "Schedule setted successfully"
                        };
                    }
                }
                catch(Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error creating/updating schedule");
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Failed to save schedule: {ex.Message}"
                    };
                }
            });
        }

        public async Task<ScheduleViewModel>GetTeacherSchedule(int teacherId)
        {
            var currentSemester = await _dbContext.Semesters
                .Where(s => s.StartDate < DateTime.Now && s.EndDate > DateTime.Now)
                .OrderByDescending(s => s.StartDate).FirstOrDefaultAsync();


            if (currentSemester == null)
                return new ScheduleViewModel
                {
                    Message = "Current Semester Hadn't Been Set Yet"
                };

            var currentSemesterId = currentSemester?.SemesterId;

            try
            {
                var scheduleRow = await _dbContext.GroupCourses
               .Include(c => c.Teacher)
               .Include(c => c.Course)
               .Include(c => c.Group)
               .Include(c => c.Schedules)
               .Where(t => t.TeacherId == teacherId)
               .Select(c => new
               {
                   GroupName = c.Group.Name,
                   Course = c.Course.Name,
                   Teacher = c.Teacher.FullName,
                   Schedule = _dbContext.Schedules.Where(s => s.SemesterId == currentSemesterId && s.GroupCourseId == c.Id).FirstOrDefault()
               }).ToListAsync();

                var schedules = scheduleRow.Select(s => new ScheduleRowViewModel
                {
                    GroupName = s.GroupName,
                    CourseName = s.Course,
                    TeacherName = s.Teacher,
                    ScheduleId = s.Schedule?.Id,
                    DayOfWeek = s.Schedule?.DayOfWeek,
                    Room = s.Schedule?.Room,
                    TimeSlot = s.Schedule?.TimeSlot
                }).ToList();

                var semester = await _dbContext.Semesters.FindAsync(currentSemesterId);
                var teacherName =  _dbContext.Teacher.Where(t => t.UserId == teacherId).Select(t => t.FullName).FirstOrDefault();

                return new ScheduleViewModel
                {
                    TeacherName = teacherName,
                    SemesterName = semester?.SemesterName,
                    Schedules = schedules
                };
            }
            catch (Exception ex)
            {
                return new ScheduleViewModel
                {
                    Message = $"Can't Load Schedule For Teacher: {ex}"
                };
            }
        }

        public async Task<ScheduleViewModel> GetStudentSchedule(int studentId)
        {
            var currentSemester = await _dbContext.Semesters
                .Where(s => s.StartDate < DateTime.Now && s.EndDate > DateTime.Now)
                .OrderByDescending(s => s.StartDate).FirstOrDefaultAsync();


            if (currentSemester == null)
                return new ScheduleViewModel
                {
                    Message = "Current Semester Hadn't Been Set Yet"
                };

            try
            {
                var currentSemesterId = currentSemester?.SemesterId;

                var groupId = _dbContext.Students.Where(s => s.UserId == studentId).Select(s => s.GroupId).FirstOrDefault();
                var groupCode = _dbContext.Group.Where(g => g.Id ==groupId).Select(g => g.Name).FirstOrDefault();

                if (groupId == null)
                    return new ScheduleViewModel
                    {
                        Message = "Student hadn't joined a group!"
                    };

                var scheduleRow = await _dbContext.GroupCourses
                   .Include(c => c.Teacher)
                   .Include(c => c.Course)
                   .Include(c => c.Group)
                   .Include(c => c.Schedules)
                   .Where(t => t.GroupId == groupId)
                   .Select(c => new
                   {
                       GroupName = c.Group.Name,
                       Course = c.Course.Name ?? "Han't joined any course",
                       Teacher = c.Teacher.FullName ?? "Han't joined any teacher",
                       Schedule = _dbContext.Schedules.Where(s => s.SemesterId == currentSemesterId && s.GroupCourseId == c.Id).FirstOrDefault()
                   }).ToListAsync();

                var schedules = scheduleRow.Select(s => new ScheduleRowViewModel
                {
                    GroupName = s.GroupName,
                    CourseName = s.Course,
                    TeacherName = s.Teacher,
                    ScheduleId = s.Schedule?.Id,
                    DayOfWeek = s.Schedule?.DayOfWeek,
                    Room = s.Schedule?.Room,
                    TimeSlot = s.Schedule?.TimeSlot
                }).ToList();

                var semester = await _dbContext.Semesters.FindAsync(currentSemesterId);
                return new ScheduleViewModel
                {
                    GroupCode = groupCode,
                    SemesterName = semester?.SemesterName,
                    Schedules = schedules
                };
            }
            catch (Exception ex)
            {
                return new ScheduleViewModel
                {
                    Message = $"Can't Load Schedule For Teacher: {ex}"
                };
            }
        }
    }
}
