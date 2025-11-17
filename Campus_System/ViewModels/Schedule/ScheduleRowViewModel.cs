using Campus_System.Models.GroupModels;

namespace Campus_System.ViewModels.Schedule
{
    public class ScheduleRowViewModel
    {
        public int GroupCourseId { get; set; }
        public string GroupName { get; set; }
        public string CourseName { get; set; }
        public string TeacherName { get; set; }

        // Existing schedule (nếu đã có)
        public int? ScheduleId { get; set; }
        public DayOfWeek? DayOfWeek { get; set; }
        public Rooms? Room { get; set; }
        public TimeSlot? TimeSlot { get; set; }
    }
}
