using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public int? MajorId { get; set; }
        [ForeignKey(nameof(MajorId))]
        public virtual ApplicationMajor Major { get; set; }
        public string StartYear { get; set; }
        public string EndYear { get; set; }
        public virtual List<ApplicationSchedule> Schedules { get; set; }
        public virtual ICollection<ApplicationStudent> Students { get; set; }
        public virtual ICollection<ApplicationGroupCourse> GroupCourses { get; set; }
    }
}