using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Campus_System.Models.GroupModels;

namespace Campus_System.Models.UserModels
{
    public class ApplicationTeacher : ApplicationUser
    {
        public string TeacherCode { get; set; }
        [Required, MaxLength(20)]
        public DateTime DateIssue { get; set; }
        public int? MajorId { get; set; }
        [ForeignKey(nameof(MajorId))]
        public virtual ApplicationMajor? Major { get; set; }
        public virtual ApplicationSchedule? Schedule { get; set; }

        public virtual ICollection<ApplicationCourse>? Courses { get; set; }
        public virtual ICollection<ApplicationGroup>? Groups { get; set; }
    }
}
