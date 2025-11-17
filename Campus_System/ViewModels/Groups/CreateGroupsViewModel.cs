using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Groups
{
    public class CreateGroupsViewModel
    {

        public int? Id { get; set; }
        public string GroupCode { get; set; }
        public int? MajorId { get; set; }
        public string? MajorName { get; set; }
        public string StartYear { get; set; }
        public string EndYear { get; set; }
    }
}
