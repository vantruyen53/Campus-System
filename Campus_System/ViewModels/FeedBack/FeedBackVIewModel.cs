using Campus_System.Models.GroupModels;

namespace Campus_System.ViewModels.FeedBack
{
    public class FeedBackVIewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public FeedbackCategory Category { get; set; }
        public RatingLevel Rating { get; set; }
        public string? Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
