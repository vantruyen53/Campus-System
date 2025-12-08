using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Course;
using Campus_System.ViewModels.Major;
using Microsoft.EntityFrameworkCore;

namespace Campus_System.Services.Implements
{
    public class MajorService : IMajorService
    {
        private readonly ApplicationDBContext _dbContext;
        public MajorService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<MajorViewModel>> GetAllMajor(MajorViewModel majorViewModel)
        {
            var query = _dbContext.Majors.AsNoTracking();
            var majorsList = await query.Select(m => new MajorViewModel
            {
                MajorId = m.Id,
                MajorName = m.MajorName,
                MajorDescription = m.MajorDescription,
                IsActive = m.IsActive
            }).ToListAsync();

            return majorsList;
        }
        public async Task<ServiceResult> CreateNewMajor(MajorViewModel majorViewModel)
        {
            var strategy =  _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    if(await _dbContext.Majors.AnyAsync(m => m.MajorName == majorViewModel.MajorName))
                    {
                        await transaction.RollbackAsync();
                        return new ServiceResult
                        {
                            Success = false,
                            Message = "Major already exists"
                        };
                    }

                    var major = new ApplicationMajor
                    {
                        MajorName = majorViewModel.MajorName,
                        MajorDescription = majorViewModel.MajorDescription,
                        IsActive = majorViewModel.IsActive
                    };

                    await _dbContext.Majors.AddAsync(major);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResult
                    {
                        Success = true,
                        Message = "Major created successfully!"
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Failed to create Major: {ex.Message}"
                    };
                }
            });
        }
        public async Task<MajorViewModel> GetAllCoursesOfMajor(MajorViewModel majorViewModel, int MajorId)
        {
            var major = await _dbContext.Majors.Include(m => m.Courses).AsNoTracking().FirstOrDefaultAsync(m => m.Id == MajorId);
            if (major == null) return null;

            return new MajorViewModel
            {
                MajorId = major.Id,
                MajorName = major.MajorName,
                MajorDescription = major.MajorDescription,
                IsActive = major.IsActive,
                Courses = major.Courses?.Select(c => new CourseViewModel
                {
                    CourseId = c.Id,
                    CourseName = c.Name,
                    CourseDescription = c.Description,
                    MajorId = c.MajorId,
                    MajorName = major.MajorName
                }).ToList() ?? new List<CourseViewModel>()
            };
        }
        public async Task<ServiceResult>UpdateMajor(MajorViewModel majorViewModel)
        {
            try
            {

                var major = await _dbContext.Majors.FirstOrDefaultAsync(m => m.Id == majorViewModel.MajorId);
                major.MajorName = majorViewModel.MajorName;
                major.MajorDescription = majorViewModel.MajorDescription;
                major.IsActive = majorViewModel.IsActive;

                _dbContext.Update(major);
                await _dbContext.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = $"Update Major: {majorViewModel.MajorId} was successfully!"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = $"Update Major Faild: {ex}"
                };
            }
        }
    }
}
