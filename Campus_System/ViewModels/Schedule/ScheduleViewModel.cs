namespace Campus_System.ViewModels.Schedule
{
    public class ScheduleViewModel
    {
        public int? SemesterId { get; set; }
        public string SemesterName { get; set; }
        public string TeacherName { get; set; }
        public string GroupCode { get; set; }
        public IEnumerable<ScheduleRowViewModel> Schedules { get; set; }

        public string? Message { get; set; }
    }
}
