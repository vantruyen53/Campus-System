using Campus_System.Models.GroupModels;

namespace Campus_System.ViewModels.FeedBack
{
    public class StudentFeedBackViewModel
    {
        //Creat Feedback
        public FeedbackCategory Category { get; set; }
        public RatingLevel Rating { get; set; }
        public string? Content { get; set; }

        //Dropdown to create
        public IEnumerable<RatingLevel> Ratings { get; set; }
        public IEnumerable<FeedbackCategory> Categories { get; set; }


        //View List FeedBack
        public List<FeedBackVIewModel> ListFeedbacks { get; set; }
    }
}
