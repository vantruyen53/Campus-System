using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationAttendance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? ScheduleId { get; set; }
        [ForeignKey(nameof(ScheduleId))]
        public virtual ApplicationSchedule? Schedule { get; set; }
        public int? StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public virtual ICollection<ApplicationStudent> Student { get; set; }
        public int GroupCouresId { get; set; }
        [ForeignKey(nameof(GroupCouresId))]
        public virtual ICollection<ApplicationGroupCourse> GroupCoures { get; set; }

        [Required, MaxLength(20)]
        public AttendaceStatus AttendaceStatus { get; set; } = AttendaceStatus.Absent;

        [MaxLength(500)]
        public string? Note { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.Now;
    }
    public enum AttendaceStatus
    {
        Absent,
        Present
    }
}