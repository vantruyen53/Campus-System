using Campus_System.Models.GroupModels;
namespace Campus_System.ViewModels.RollCall
{
    public class StudentsAttdanceDTOViewModel
    {
        public int GroupCourseId { get; set; }
        public int StudentId { get; set; } 
        public int StudentStatus { get; set; }
        public string? Note { get; set; } = null;
    }
}
