using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationGroupCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? GroupId { get; set; }
        [ForeignKey(nameof(GroupId))]
        public virtual ApplicationGroup Group { get; set; }
        public int? CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public virtual ApplicationCourse? Course { get; set; }
        public int? SemesterId { get; set; }
        [ForeignKey(nameof(SemesterId))]
        public virtual ApplicationSemester Semester { get; set; }

        public int? TeacherId { get; set; }
        [ForeignKey(nameof(TeacherId))]
        public virtual ApplicationTeacher Teacher { get; set; }
        public virtual ICollection<ApplicationSchedule> Schedules { get; set; }
    }
}