using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? MajorId { get; set; }
        [ForeignKey(nameof(MajorId))]
        public virtual ApplicationMajor Major { get; set; }

        public virtual ICollection<ApplicationGroupCourse> GroupCourses { get; set; }
        public virtual ICollection<ApplicationSchedule> Schedules { get; set; }
        public virtual ICollection<ApplicationAssignment> Assignments { get; set; }
    }
}