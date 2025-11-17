using Campus_System.Models.GroupModels;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Schedule
{
    public class CreateScheduleViewModel
    {
        [Required]
        public int GroupCourseId { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public Rooms Room { get; set; }

        [Required]
        public TimeSlot TimeSlot { get; set; }
    }
}
