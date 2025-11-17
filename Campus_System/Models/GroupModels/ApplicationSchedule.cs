using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int GroupCourseId { get; set; }
        [ForeignKey(nameof(GroupCourseId))]
        public virtual ApplicationGroupCourse GroupCourse { get; set; }
        public int? SemesterId { get; set; }
        [ForeignKey(nameof(SemesterId))]
        public virtual ApplicationSemester Semester { get; set; }
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public  Rooms Room { get; set; }
        [Required]
        public TimeSlot TimeSlot { get; set; }
    }

    public enum Rooms
    {
        R1,
        R2, 
        R3,
        R4,
        R5,
        R7,
        R8,
        R9,
        R10
    }
    public enum TimeSlot
    {
        [Display(Name = "7:00AM - 11:30AM")]
        Morning = 1,

        [Display(Name = "13:00PM - 17:00PM")]
        Afternoon = 2
    }

    public static class TimeSlotExtensions
    {
        public static string GetDisplayName(this TimeSlot slot)
        {
            return slot.GetType()
                .GetMember(slot.ToString())[0]
                .GetCustomAttributes(typeof(DisplayAttribute), false)
                .Cast<DisplayAttribute>()
                .FirstOrDefault()?.Name;
        }
    }
}