using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.RollCall;
using Microsoft.EntityFrameworkCore;

namespace Campus_System.Services.Implements
{
    public class RollCallService : IRollCallService
    {
        public readonly ApplicationDBContext _dbContext;
        public readonly ILogger<RollCallService> _logger;
        public RollCallService(ApplicationDBContext dbContext, ILogger<RollCallService> logger) 
        { 
            _dbContext = dbContext;
            _logger = logger;
        }
        public async Task<RollCallViewModel> GetGroupAssigned(int teacherId)
        {
            var currentSemester = await _dbContext.Semesters
            .Where(s => s.StartDate < DateTime.Now && s.EndDate > DateTime.Now).FirstOrDefaultAsync();

            if (currentSemester == null)
            {
                throw new Exception("Semester Hadn't Been Set yet");
            }
            try
            {

                var groupOfTeacher = await _dbContext.GroupCourses
                    .Include(g => g.Group)
                    .Where(t => t.TeacherId == teacherId)
                    .Select(gc => new GroupRowCallViewModel
                    {
                        GroupId = gc.Group.Id,
                        GroupName = gc.Group.Name
                    }).ToListAsync();

                return new RollCallViewModel
                {
                    GroupAssigned = groupOfTeacher
                };
            }
            catch
            {
                throw new Exception("========================================================================================= " +
                    "Faild to load grouplist =========================================================================================");
            }
            
        }

        public async Task<RollCallViewModel> GetListStudentForRollCall(int teacherId, int groupId)
        {
            try
            {
                var currentSemesterId = await _dbContext.Semesters
               .Where(s => s.StartDate < DateTime.Now && s.EndDate > DateTime.Now)
               .Select(s => s.SemesterId).FirstOrDefaultAsync();

                var semester = await _dbContext.Semesters.Where(s => s.SemesterId == currentSemesterId)
                    .Select(s => s.SemesterName).FirstOrDefaultAsync();

                var groupAssigned = await GetGroupAssigned(teacherId);

                var courseId = await _dbContext.GroupCourses
                    .Include(c => c.Course)
                    .Where(x => x.TeacherId == teacherId && x.GroupId == groupId && x.SemesterId == currentSemesterId)
                    .Select(c => c.CourseId).FirstOrDefaultAsync();

                var groupCourseId = await _dbContext.GroupCourses
                    .Include(c => c.Course)
                    .Where(x => x.TeacherId == teacherId && x.GroupId == groupId)
                    .Select(c => c.Id).FirstOrDefaultAsync();

                var course = _dbContext.Course.Where(c => c.Id == courseId).Select(c => c.Name).FirstOrDefault();
                var group = _dbContext.Group.Where(g => g.Id == groupId).Select(g => g.Name).FirstOrDefault();
                var teacherName = _dbContext.Teacher.Where(t => t.UserId == teacherId).Select(t => t.FullName).FirstOrDefault();

                var listStudent = await _dbContext.Students
                    .Where(g => g.GroupId == groupId)
                    .Select(n => new StudentRowForRollCallViewModel
                    {
                        StudentId = n.UserId,
                        StudentName = n.FullName
                    }).ToListAsync();

                return new RollCallViewModel
                {
                    GroupCourseId = groupCourseId,
                    TeacherName = teacherName,
                    SemesterName = semester,
                    CourseCode = course,
                    GroupCode = group,
                    GroupAssigned = groupAssigned.GroupAssigned,
                    Students = listStudent
                };
            }
            catch
            {
                throw new Exception(" =========================================================================================" +
                    "Fail to load student list =========================================================================================");
            }
        }

        public async Task<ServiceResult> ActionAttendance(List<StudentsAttdanceDTOViewModel> attendanceData, int groupCourseid)
        {
            var stratery = _dbContext.Database.CreateExecutionStrategy();
            return await stratery.ExecuteAsync<ServiceResult>(async () => {
                await using var trasaction = await _dbContext.Database.BeginTransactionAsync();

                try
                {
                    _logger.LogInformation($"===== Bắt đầu lưu điểm danh cho {attendanceData.Count} học sinh");

                    var attendanceRecords = new List<ApplicationAttendance>();

                    foreach (var s in attendanceData)
                    {
                        var record = new ApplicationAttendance
                        {
                            StudentId = s.StudentId,
                            GroupCouresId = groupCourseid,
                            AttendaceStatus = (AttendaceStatus)s.StudentStatus,
                            Note = s.Note,
                            RecordedAt = DateTime.Now
                        };

                        attendanceRecords.Add(record);
                        _logger.LogInformation($"Thêm record: StudentId={s.StudentId}, Status={s.StudentStatus}");
                    }

                    _logger.LogInformation("===== Bắt đầu AddRangeAsync");
                    await _dbContext.Attendances.AddRangeAsync(attendanceRecords);

                    _logger.LogInformation("===== Bắt đầu SaveChangesAsync");
                    var savedCount = await _dbContext.SaveChangesAsync();
                    _logger.LogInformation($"===== Đã SaveChanges: {savedCount} records");

                    _logger.LogInformation("===== Bắt đầu CommitAsync");
                    await trasaction.CommitAsync();
                    _logger.LogInformation("===== CommitAsync THÀNH CÔNG!");

                    return new ServiceResult
                    {
                        Success = true,
                        Message = $"Điểm danh thành công {savedCount} học sinh"
                    };
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "===== LỖI khi lưu điểm danh");
                    await trasaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Can't Save Attendance Result: " + ex.Message
                    };
                }
            });
        }
    }
}
