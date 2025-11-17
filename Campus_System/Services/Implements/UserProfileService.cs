using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Profile;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Campus_System.Services.Implements
{
    public class UserProfileService : IUserProfileService
    {
        private readonly ApplicationDBContext _dbContext;
        public UserProfileService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<ApplicationMajor>> GetAllMajorsAsync()
        {
            var majors = await _dbContext.Majors.OrderBy(d => d.MajorName).ToListAsync();
            return (majors ?? new List<ApplicationMajor>());
        }
        public async Task<(IEnumerable<ApplicationMajor> Majors, IEnumerable<ApplicationGroup> Groups)> GetAllGroupAndMajor()
        {
            var majors = await _dbContext.Majors.OrderBy(m => m.MajorName).ToListAsync();
            var groups = await _dbContext.Group.OrderBy(g => g.Name).ToListAsync();

            return (majors, groups);
        }
       
        
        public async Task<List<StudentDetailsViewModel>> GetListStudentsAsync(UserListFilterViewModel filter)
        {
            var query = _dbContext.Students.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search;
                var searchUpper = search.ToUpperInvariant();
                if (search.All(char.IsDigit))
                {
                    query = query.Where(p => p.Phone == filter.Search);
                } 
                else if (search.Contains("@"))
                {
                    query = query.Where(e => e.Email == filter.Search);
                }
                else
                {
                    query = query.Where(u => (u.FullName!.StartsWith(searchUpper)));
                }
            }

            if (filter.Status != null)
            {
                query = query.Where(a => a.Status == filter.Status);
            }
            if(filter.EmailConfirmed.HasValue) 
                query = query.Where(c => c.IsConfirmed == filter.EmailConfirmed);

            var studentsList = await query
               .Include(s => s.Major)
               .Include(s => s.Group)
               .Select(u => new StudentDetailsViewModel
               {
                   StudentName = u.FullName,
                   StudentRole = u.UserRole,
                   StudentCode = u.StudentCode,
                   StudentEmail = u.Email,
                   StudentEmailConfirmed = u.IsConfirmed,
                   StudentPhone = u.Phone,
                   StudentDob = u.DateOfBirth ?? DateTime.MinValue,
                   StudentAddress = u.Address,
                   StudentMajor = u.Major.MajorName,
                   StudentDateissue = u.DateIssue,
                   StudentStatus = u.Status,
                   StudentGPA = (float?)u.GPA,
                   StudentGroup = u.Group.Name
               })
               .ToListAsync(); // Thêm ToListAsync()

            return studentsList;
        }
        public async Task<List<TeacherDetailViewModel>> GetListTeachersAsync(UserListFilterViewModel filter)
        {
            var query = _dbContext.Teacher.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search;
                var searchUpper = search.ToUpperInvariant();
                if (search.All(char.IsDigit))
                {
                    query = query.Where(p => p.Phone == filter.Search);
                }
                else if (search.Contains("@"))
                {
                    query = query.Where(e => e.Email == filter.Search);
                }
                else
                {
                    query = query.Where(u => (u.FullName!.StartsWith(searchUpper)));
                }
            }

            if (filter.EmailConfirmed.HasValue)
                query = query.Where(c => c.IsConfirmed == filter.EmailConfirmed);

            var teachersList = await query
                .Include(d => d.Major)
               .Select(u => new TeacherDetailViewModel
               {
                   TeacherName = u.FullName,
                   TeachertRole = u.UserRole,
                   TeacherCode = u.TeacherCode,
                   TeacherEmail = u.Email,
                   TeacherEmailConfirmed = u.IsConfirmed,
                   TeacherPhone = u.Phone,
                   TeacherDob = u.DateOfBirth ?? DateTime.MinValue,
                   TeacherAddress = u.Address,
                   TeacherMajorName = u.Major.MajorName,
                   TeacherDateissue = u.DateIssue
               })
               .ToListAsync(); // Thêm ToListAsync()

            return teachersList;
        }
       
       
        public async Task<ServiceResult> CreateStudentAsync(StudentDetailsViewModel studentViewModel)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                var existingUser = await _dbContext.User
                        .FirstOrDefaultAsync(u => u.Email == studentViewModel.StudentEmail);

                if (existingUser != null)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Email already exists!"
                    };
                }
                //checked sutdent code is existed
                var existingStudent = await _dbContext.Students
               .FirstOrDefaultAsync(s => s.StudentCode == studentViewModel.StudentCode);

                if (existingStudent != null)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Student code already exists!"
                    };
                }
                try
                {
                    var student = new ApplicationStudent
                    {
                        FullName = studentViewModel.StudentName,
                        UserRole = "Student",
                        StudentCode = studentViewModel.StudentCode,
                        Email = studentViewModel.StudentEmail,
                        IsConfirmed = false,
                        PasswordHash = null,
                        PasswordSalt = null,
                        Phone = studentViewModel.StudentPhone ?? null,
                        DateOfBirth = studentViewModel.StudentDob ?? DateTime.MinValue,
                        Address = studentViewModel.StudentAddress ?? null,
                        MajorId = studentViewModel.StudentMajorId?? null,
                        DateIssue = studentViewModel.StudentDateissue,
                        Status = studentViewModel.StudentStatus,
                        GPA = studentViewModel.StudentGPA ?? null,
                        GroupId = studentViewModel.StudentGroupid?? null,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        ModifiedOn = null,
                        LastLogin = null,
                    };

                    var create = await _dbContext.Students.AddAsync(student);

                    await _dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return new ServiceResult
                    {
                        Success = true,
                        Message = "Student created successfully!",
                        UserId = student.UserId,
                        Role = student.UserRole
                    };
                }
                catch(Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Failed to create student: {ex.Message}!"
                    };
                }
            });
        }
        public async Task<ServiceResult> CreateTeacherAsync(TeacherDetailViewModel teacherViewModel)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();

                if (await _dbContext.User.AnyAsync(u => u.Email == teacherViewModel.TeacherEmail))
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Email already exists!"
                    };
                }

                //checked teacher code is existed
                if (await _dbContext.Teacher.AnyAsync(t => t.TeacherCode == teacherViewModel.TeacherCode))
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Teacher code already exists!"
                    };
                }
                try
                {
                    var teacher = new ApplicationTeacher
                    {
                        FullName = teacherViewModel.TeacherName,
                        UserRole = "Teacher",
                        TeacherCode = teacherViewModel.TeacherCode,
                        Email = teacherViewModel.TeacherEmail,
                        IsConfirmed = false,
                        PasswordHash = null,
                        PasswordSalt = null,
                        Phone = teacherViewModel.TeacherPhone,
                        DateOfBirth = teacherViewModel.TeacherDob ?? DateTime.MinValue,
                        Address = teacherViewModel.TeacherAddress,
                        MajorId = teacherViewModel.TeacherMajorId?? null,
                        DateIssue = teacherViewModel.TeacherDateissue,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        ModifiedOn = null,
                        LastLogin = null,
                    };

                    await _dbContext.Teacher.AddAsync(teacher);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResult
                    {
                        Success = true,
                        Message = "Teacher created successfully!",
                        UserId = teacher.UserId,
                        Role = teacher.UserRole
                    };
                }
                catch (Exception ex)
                {
                    var error =
                          "FullName: " + teacherViewModel.TeacherName +
                          " - UserRole: Teacher" +
                          " - TeacherCode: " + teacherViewModel.TeacherCode +
                          " - Email: " + teacherViewModel.TeacherEmail +
                          " - IsConfirmed: false" +
                          " - PasswordHash: null" +
                          " - PasswordSalt: null" +
                          " - Phone: " + teacherViewModel.TeacherPhone +
                          " - DateOfBirth: " + (teacherViewModel.TeacherDob?.ToString("yyyy-MM-dd") ?? "DateTime.MinValue") +
                          " - Address: " + teacherViewModel.TeacherAddress +
                          " - MajorId: " + (teacherViewModel.TeacherMajorId?.ToString() ?? "null") +
                          " - DateIssue: " + (teacherViewModel.TeacherDateissue.ToString("yyyy-MM-dd") ?? "null") +
                          " - IsActive: true" +
                          " - CreatedOn: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                          " - ModifiedOn: null" +
                          " - LastLogin: null";
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = error
                    };
                }
            });
        }
       
        
        public async Task<StudentDetailsViewModel> GetStudentProfileAsync(int userId)
        {
            var student = await _dbContext.Students
            .Include(s => s.Major)
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return null;

            return new StudentDetailsViewModel
            {
                StudentName = student.FullName,
                StudentRole = student.UserRole,
                StudentCode = student.StudentCode,
                StudentEmail = student.Email,
                StudentEmailConfirmed = student.IsConfirmed,
                StudentPhone = student.Phone,
                StudentDob = student.DateOfBirth ?? DateTime.MinValue,
                StudentAddress = student.Address,
                StudentMajor = student.Major?.MajorName,
                StudentDateissue = student.DateIssue,
                StudentStatus = student.Status,
                StudentGPA = (float?)student.GPA,
                StudentGroup = student.Group?.Name
            };
        }
        public async Task<TeacherDetailViewModel> GetTeacherProfileAsync(int userId)
        {
            var teacher = await _dbContext.Teacher
            .Include(d => d.Major)
            .FirstOrDefaultAsync(s => s.UserId == userId);

            if (teacher == null)
                return null;

            return new TeacherDetailViewModel
            {
                TeacherName = teacher.FullName,
                TeachertRole = teacher.UserRole,
                TeacherCode = teacher.TeacherCode,
                TeacherEmail = teacher.Email,
                TeacherEmailConfirmed = teacher.IsConfirmed,
                TeacherPhone = teacher.Phone,
                TeacherDob = teacher.DateOfBirth ?? DateTime.MinValue,
                TeacherAddress = teacher.Address,
                TeacherMajorName = teacher.Major?.MajorName,
                TeacherDateissue = teacher.DateIssue
            };
        }
    }
}
