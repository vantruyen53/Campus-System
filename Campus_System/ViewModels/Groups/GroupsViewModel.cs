using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;

namespace Campus_System.ViewModels.Groups
{
    public class GroupsViewModel
    {
        public IEnumerable<CreateGroupsViewModel> Groups { get; set; }
        public IEnumerable<ApplicationMajor>? Majors { get; set; }
        public string GroupCode { get; set; }
        public int? MajorId { get; set; }
        public string MajorName { get; set; }
        public string StartYear { get; set; }
        public string EndYear { get; set; }
    }
}
