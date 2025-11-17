using Campus_System.Models;
using Campus_System.Models.GroupModels;
using Campus_System.Models.UserModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Numerics;
namespace Campus_System.Data
{
    public class ApplicationDBContext :DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        public DbSet<ApplicationUser> User { get; set; }
        public DbSet<ApplicationStudent> Students { get; set; }
        public DbSet<ApplicationTeacher> Teacher { get; set; }
        public DbSet<ApplicationMajor> Majors { get; set; }
        public DbSet<ApplicationSemester> Semesters { get; set; }
        public DbSet<ApplicationCourse> Course { get; set; }
        public DbSet<ApplicationSchedule> Schedules { get; set; }
        public DbSet<ApplicationFeedback> Feedbacks { get; set; }
        public DbSet<ApplicationAttendance> Attendances { get; set; }
        public DbSet<ApplicationAssignment> Assignments { get; set; }
        public DbSet<ApplicationGroup> Group { get; set; }
        public DbSet<ApplicationGroupCourse> GroupCourses {  get; set; }
        //public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<ApplicationStudent>().ToTable("Students");
            modelBuilder.Entity<ApplicationTeacher>().ToTable("Teachers");

            modelBuilder.Entity<ApplicationUser>().Property(u => u.UserId).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationMajor>().Property(m => m.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationCourse>().Property(c => c.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationGroup>().Property(g => g.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationGroupCourse>().Property(gc => gc.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationSemester>().Property(s => s.SemesterId).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationSchedule>().Property(s => s.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationAssignment>().Property(a => a.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationAttendance>().Property(a => a.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<ApplicationFeedback>().Property(f => f.Id).ValueGeneratedOnAdd();

            // Tắt cascade delete để tránh conflict
            modelBuilder.Entity<ApplicationStudent>()
                .HasOne(s => s.Major)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationStudent>()
                .HasOne(s => s.Group)
                .WithMany(g => g.Students)
                .OnDelete(DeleteBehavior.Restrict);

            // GroupCourses relationships
            modelBuilder.Entity<ApplicationGroupCourse>()
                .HasOne(gc => gc.Group)
                .WithMany(g => g.GroupCourses)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationGroupCourse>()
                .HasOne(gc => gc.Course)
                .WithMany(c => c.GroupCourses)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationGroupCourse>()
                .HasOne(gc => gc.Semester)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationSchedule>()
               .HasOne(s => s.GroupCourse)
               .WithMany(gc => gc.Schedules)
               .HasForeignKey(s => s.GroupCourseId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationSchedule>()
                .HasOne(s => s.Semester)
                .WithMany(sem => sem.Schedules)
                .HasForeignKey(s => s.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ THÊM: Unique constraint để tránh duplicate schedule
            modelBuilder.Entity<ApplicationSchedule>()
                .HasIndex(s => new { s.GroupCourseId, s.SemesterId })
                .IsUnique()
                .HasDatabaseName("IX_Schedule_GroupCourse_Semester");

            // ✅ THÊM: Index cho performance
            modelBuilder.Entity<ApplicationSchedule>()
                .HasIndex(s => new { s.DayOfWeek, s.Room, s.TimeSlot, s.SemesterId })
                .HasDatabaseName("IX_Schedule_Conflict_Check");


            modelBuilder.Entity<ApplicationUser>().HasData(
               new ApplicationUser
               {
                   UserId = 1,
                   UserRole = "Admin",
                   Email = "admin1@campus.com",
                   PasswordHash = null,
                   PasswordSalt = null,
                   IsConfirmed = false,
                   FullName = "Super Admin",
                   DateOfBirth = new DateTime(1990, 1, 1),
                   Phone = "0900000001",
                   Address = "Da Nang",
                   IsActive = true,
                   CreatedOn = new DateTime(2024, 11, 11),
                   ModifiedOn = null,
                   LastLogin = null
               });
        }
    }
}
