using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationFeedback
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int? StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public virtual ApplicationStudent Student { get; set; }

        public FeedbackCategory Category { get; set; }
        public RatingLevel Rating { get; set; }

        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public enum FeedbackCategory 
    { 
        Teacher,
        Enviroment,
        Device,
        Letter
    }

    public enum RatingLevel
    {
        VeryGood,
        Good,
        Normal,
        Bad
    }
}