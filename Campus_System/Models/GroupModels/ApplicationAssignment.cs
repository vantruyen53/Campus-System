using Campus_System.Models.UserModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Campus_System.Models.GroupModels
{
    public class ApplicationAssignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Title { get; set; }

        [Range(0, 100)]
        public double Score { get; set; } = 100;

        [Required]
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public virtual ApplicationCourse Course { get; set; }

        public DateTime DueDate { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public virtual ApplicationStudent? Student { get; set; }

        public DateTime? SubmittedAt { get; set; }

        [MaxLength(1000)]
        public string? TeacherComment { get; set; }
    }
}
