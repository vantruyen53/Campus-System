using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.UpdateUser;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Campus_System.Services.Implements
{
    public class UpdateService : IUpdateService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly ILogger<UpdateService> _logger;
        public UpdateService(ApplicationDBContext dbContext, ILogger<UpdateService> logger) 
        { 
            _dbContext = dbContext; 
            _logger = logger;
        }


        public async Task<GetStudentForUpdate> GetEmptyUpdateModel()
        {
            var (majors, groups) = await GetAllGroupAndMajorAsync();
            var statuses = Enum.GetValues(typeof(StudentStatus)).Cast<StudentStatus>();

            return new GetStudentForUpdate
            {
                Majors = majors,
                Groups = groups,
                StudentStatuses = statuses
            };
        }


        //GET LIST FOR DROPDOWN
        public async Task<IEnumerable<ApplicationMajor>> GetAllMajorsAsync()
        {
            return await _dbContext.Majors.OrderBy(d => d.MajorName).ToListAsync();
        }
        public async Task<(IEnumerable<ApplicationMajor> Majors, IEnumerable<ApplicationGroup> Groups)> GetAllGroupAndMajorAsync()
        {
            var majors = await _dbContext.Majors
               .OrderBy(m => m.MajorName)
               .ToListAsync();

            var groups = await _dbContext.Group
                .OrderBy(g => g.Name)
                .ToListAsync();

            return (majors, groups);
        }
       

        //GET INFOR FOR EDIT
        public async Task<GetStudentForUpdate> GetStudentForEditAsync(string studentCode)
        {
            try
            {
                var studentCodeTrim = studentCode.Trim();
                var student = await _dbContext.Students
                .AsNoTracking()
                .Include(s => s.Major)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.StudentCode == studentCodeTrim);


                if (student == null)
                {
                    _logger.LogWarning("==============================================================================================================================================================" +
                        "Student not found with code: {StudentCode}==============================================================================================================================================================", studentCode);
                    return null;  // Trả về null, controller sẽ xử lý
                }

                var (majors, groups) = await GetAllGroupAndMajorAsync();

                var statuses = Enum.GetValues(typeof(StudentStatus)).Cast<StudentStatus>();

                var result = new GetStudentForUpdate
                {
                    StudentId = student.UserId,
                    StudenName = student?.FullName,
                    StudentCode = student?.StudentCode,
                    StudenRole = student.UserRole,
                    StudenEmail = student?.Email,
                    StudenIsConfirmed = student.IsConfirmed,
                    DateOfBirth = student.DateOfBirth,
                    Phone = student.Phone,
                    Address = student.Address,
                    LastLogin = student.LastLogin,
                    IsActive = student.IsActive ,
                    CreatedOn = student.CreatedOn,
                    ModifiedOn = student.ModifiedOn,
                    DateIssue = student.DateIssue,
                    Status = student.Status,
                    GPA = student.GPA,
                    MajorId = student.MajorId,
                    MajorName = student.Major?.MajorName,
                    GroupId = student.GroupId,
                    GroupName = student.Group?.Name,
                    Majors = majors,
                    Groups = groups,
                    StudentStatuses = statuses
                };

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("==============================================================================================================================================================" +
                        "Faild to load: {StudentCode}==============================================================================================================================================================", studentCode);
                return null;
            }
        }
        public async Task<GetTeacherForUpdate> GetTeacherForEditAsync(string teacherCode)
        {
            if (string.IsNullOrWhiteSpace(teacherCode)) return null;

            var teacher = await _dbContext.Teacher.AsNoTracking()
                .Include(d => d.Major)
                .FirstOrDefaultAsync(t => t.TeacherCode == teacherCode);

            if (teacher == null) return null;

            var majors = await GetAllMajorsAsync();

            try
            {
                var result = new GetTeacherForUpdate
                {
                    TeacherId = teacher.UserId,
                    TeacherName = teacher.FullName,
                    TeacherCode = teacher.TeacherCode,
                    TeacherRole = teacher.UserRole,
                    TeacherEmail = teacher.Email,
                    TeacherIsConfirmed = teacher.IsConfirmed,
                    DateOfBirth = teacher.DateOfBirth,
                    TeacherPhone = teacher.Phone,
                    TeacherAddress = teacher.Address,
                    TeacherLastLogin = teacher.LastLogin,
                    TeacherIsActive = teacher.IsActive,
                    TeacherCreatedOn = teacher.CreatedOn,
                    DateIssue = teacher.DateIssue,
                    TeacherModifiedOn = teacher.ModifiedOn,
                    MajorId = teacher.MajorId,
                    MajorName = teacher.Major?.MajorName,
                    Majors = majors
                };
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load user with: {teacherCode}", teacherCode);
                return null;
            }
        }


        //UPDATE INFORMATION
        public async Task<ServiceResult> UpdateStudentInforAsync(GetStudentForUpdate studentForUpdate)
        {
            var studentUpdate = await _dbContext.Students.FirstOrDefaultAsync(u => u.StudentCode == studentForUpdate.StudentCode);

            if (studentUpdate == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = $"Student {studentForUpdate.StudenName} dosen't exists!"
                };

            try
            {
                studentUpdate.FullName = studentForUpdate.StudenName;
                studentUpdate.StudentCode = studentForUpdate?.StudentCode;
                studentUpdate.UserRole = studentForUpdate.StudenRole;
                studentUpdate.Email = studentForUpdate?.StudenEmail;
                studentUpdate.IsConfirmed = studentForUpdate.StudenIsConfirmed;
                studentUpdate.DateOfBirth = studentForUpdate.DateOfBirth;
                studentUpdate.Phone = studentForUpdate.Phone;
                studentUpdate.Address = studentForUpdate.Address;
                studentUpdate.LastLogin = DateTime.Now;
                studentUpdate.IsActive = studentForUpdate.IsActive;
                studentUpdate.ModifiedOn = DateTime.Now;
                studentUpdate.Status = studentForUpdate.Status;
                studentUpdate.GPA = studentForUpdate.GPA;
                studentUpdate.MajorId = studentForUpdate.MajorId;
                studentUpdate.GroupId = studentForUpdate.GroupId;

                _dbContext.Update(studentUpdate);
                await _dbContext.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = $"Update Student: {studentUpdate.StudentCode} was successfully!"
                };
            }
            catch
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = $"Update Student: {studentUpdate.StudentCode} was failded!"
                };
            }
        }
        public async Task<ServiceResult> UpdateTeacherInforAsync(GetTeacherForUpdate teacherForUpdate)
        {
            var teacherUpdate = await _dbContext.Teacher.FirstOrDefaultAsync(u => u.TeacherCode == teacherForUpdate.TeacherCode);

            if (teacherForUpdate == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = $"Teacher {teacherForUpdate.TeacherName} dosen't exists!"
                };

            try
            {
                teacherUpdate.FullName = teacherForUpdate.TeacherName;
                teacherUpdate.TeacherCode = teacherForUpdate.TeacherCode;
                teacherUpdate.UserRole = teacherForUpdate.TeacherRole;
                teacherUpdate.Email = teacherForUpdate.TeacherEmail;
                teacherUpdate.IsConfirmed = teacherForUpdate.TeacherIsConfirmed;
                teacherUpdate.DateOfBirth = teacherForUpdate.DateOfBirth;
                teacherUpdate.Phone = teacherForUpdate.TeacherPhone;
                teacherUpdate.Address = teacherForUpdate.TeacherAddress;
                teacherUpdate.IsActive = teacherForUpdate.TeacherIsActive;
                teacherUpdate.ModifiedOn = teacherForUpdate.TeacherModifiedOn;
                teacherUpdate.MajorId = teacherForUpdate.MajorId;

                _dbContext.Update(teacherUpdate);
                await _dbContext.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = $"Update Teacher: {teacherForUpdate.TeacherCode} was successfully!"
                };
            }
            catch
            {
                return new ServiceResult
                {
                    Success = true,
                    Message = $"Update Teacher: {teacherForUpdate.TeacherName} was failded!"
                };
            }
        }
    }
}
