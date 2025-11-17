using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationMajor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string MajorName { get; set; }
        public string MajorDescription { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<ApplicationGroup>? Groups { get; set; }
        public virtual ICollection<ApplicationCourse>? Courses { get; set; }
    }
}