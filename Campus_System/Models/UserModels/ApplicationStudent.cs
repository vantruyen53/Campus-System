using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Campus_System.Models.GroupModels;

namespace Campus_System.Models.UserModels
{
    public class ApplicationStudent : ApplicationUser
    {
        public string StudentCode { get; set; } = null;
        public DateTime DateIssue { get; set; }
        public StudentStatus? Status { get; set; } = StudentStatus.Learning;
        public double? GPA { get; set; } = null;
        public int? MajorId { get; set; }
        [ForeignKey(nameof(MajorId))]
        public virtual ApplicationMajor? Major { get; set; }



        public int? GroupId { get; set; }
        [ForeignKey(nameof(GroupId))]
        public virtual ApplicationGroup? Group { get; set; }

        public virtual ICollection<ApplicationFeedback>? Feedbacks { get; set; }
        public virtual ICollection<ApplicationAssignment>? Assignment { get; set; }
        public virtual ICollection<ApplicationAttendance>? Attendances { get; set; }
    }
    public enum StudentStatus
    {
        Learning,
        Graduated,
        Suspended,
        Withdrawn
    }
}
