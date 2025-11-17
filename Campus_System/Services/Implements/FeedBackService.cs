using Campus_System.Data;
using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.FeedBack;
using Microsoft.EntityFrameworkCore;

namespace Campus_System.Services.Implements
{
    public class FeedBackService : IFeedBackService
    {
        public readonly ApplicationDBContext _dbContext;
        public FeedBackService(ApplicationDBContext dbContext) { _dbContext = dbContext; }
        public async Task<List<FeedBackVIewModel>> GetAllFeedBack(FeedBackFilterViewModel filterViewModel)
        {
            try
            {
                var query = _dbContext.Feedbacks.AsNoTracking();

                if (filterViewModel.Category.HasValue)
                {
                    query = query.Where(f => f.Category == filterViewModel.Category.Value);
                }

                if (filterViewModel.Rating.HasValue)
                {
                    query = query.Where(f => f.Rating == filterViewModel.Rating.Value);
                }


                var listFeedBack = await query.Include(f => f.Student)
                    .Select( f => new FeedBackVIewModel
                    {   
                        StudentName = f.Student.FullName,
                        Category = f.Category,
                        Rating = f.Rating,
                        Content = f.Content,
                        CreatedAt = f.CreatedAt,
                    }).ToListAsync();

                return listFeedBack;
            }
            catch
            {
                throw new Exception("Dữ liệu phản hồi không thể truy xuất.");
            }
        }

        public async Task<ServiceResult> CreateFeedBackAsync(FeedBackVIewModel feedBackVIewModel, int studentId)
        {
            var stratery = _dbContext.Database.CreateExecutionStrategy();
            return await stratery.ExecuteAsync<ServiceResult>(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    var feebacd = new ApplicationFeedback
                    {
                        StudentId = studentId,
                        Category = feedBackVIewModel.Category,
                        Rating = feedBackVIewModel.Rating,
                        Content = feedBackVIewModel.Content,
                        CreatedAt = DateTime.Now
                    };

                    await _dbContext.AddAsync(feebacd);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResult
                    {
                        Success = true,
                        Message = "Create feedback successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = $"Error to create feedback: {ex}"
                    };
                }
            });
        }
        public async Task<StudentFeedBackViewModel>GetStudentFeedbackAsync(int studentId)
        {
            var category = Enum.GetValues(typeof(FeedbackCategory)).Cast<FeedbackCategory>();
            var rating = Enum.GetValues(typeof(RatingLevel)).Cast<RatingLevel>();

            var studentFeedBack = await _dbContext.Feedbacks.Where(s => s.StudentId == studentId)
                .Select(s => new FeedBackVIewModel
                {
                    Category = s.Category,
                    Rating = s.Rating,
                    Content = s.Content,
                    CreatedAt = s.CreatedAt
                }).ToListAsync();   

            return new StudentFeedBackViewModel
            {
                Categories = category,
                Ratings = rating,
                ListFeedbacks = studentFeedBack
            };
        }
    }
}
