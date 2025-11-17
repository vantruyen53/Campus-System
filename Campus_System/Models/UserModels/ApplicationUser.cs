using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Campus_System.Models.UserModels
{
    public class ApplicationUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        public string? UserRole { get; set; }
        [EmailAddress, Required]
        public string? Email { get; set; }
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public Boolean IsConfirmed { get; set; } = false;
        public string FullName { get; set; } = null;

        public DateTime? DateOfBirth { get; set; } = null;
        public string? Phone { get; set; } = null;
        public string? Address { get; set; } = null;
        public DateTime? LastLogin { get; set; } = null;
        public Boolean IsActive { get; set; } = true;
        //Audit Columns
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; } = null;
    }
}
