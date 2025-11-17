using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;

namespace Campus_System.ViewModels.Profile
{
    public class UserListFilterViewModel
    {
        [Display(Name = "Search")]
        [StringLength(100, ErrorMessage = "Search text cannot exceed 100 characters.")]
        public string? Search { get; set; } // Search by Email/UserName/First/Last/Phone
        [Display(Name = "Active Status")]
        public StudentStatus? Status { get; set; } // All/Active/Inactive
        [Display(Name = "Email Confirmation")]
        public bool? EmailConfirmed { get; set; } // All/Confirmed/Unconfirmed
    }
}
