using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Classroom> Classrooms { get; set; } = null!;
        public DbSet<Assignment> Assignments { get; set; } = null!;
        public DbSet<AssignmentClassroom> AssignmentClassrooms { get; set; } = null!;
        public DbSet<AssignmentStudent> AssignmentStudents { get; set; } = null!;
        public DbSet<Submission> Submissions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Assignment - AppUser (Teacher) ilişkisi
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Teacher)
                .WithMany(u => u.GivenAssignments)
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assignment - Course ilişkisi
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Course)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Submission - Assignment ilişkisi
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Submission - AppUser (Student) ilişkisi
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Student)
                .WithMany(u => u.Submissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course - AppUser (Teacher) ilişkisi
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Teacher)
                .WithMany(u => u.TaughtCourses)
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            // AssignmentClassroom (Çoka-Çok: Ödev - Sınıf ilişkisi)
            modelBuilder.Entity<AssignmentClassroom>()
                .HasKey(ac => new { ac.AssignmentId, ac.ClassroomId });

            modelBuilder.Entity<AssignmentClassroom>()
                .HasOne(ac => ac.Assignment)
                .WithMany(a => a.AssignmentClassrooms)
                .HasForeignKey(ac => ac.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssignmentClassroom>()
                .HasOne(ac => ac.Classroom)
                .WithMany(c => c.AssignmentClassrooms)
                .HasForeignKey(ac => ac.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);

            // AppUser (Student) - Classroom ilişkisi
            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Classroom)
                .WithMany(c => c.Students)
                .HasForeignKey(u => u.ClassroomId)
                .OnDelete(DeleteBehavior.SetNull);

            // AssignmentStudent (Çoka-Çok: Ödev - Öğrenci ilişkisi)
            modelBuilder.Entity<AssignmentStudent>()
                .HasKey(ast => new { ast.AssignmentId, ast.StudentId });

            modelBuilder.Entity<AssignmentStudent>()
                .HasOne(ast => ast.Assignment)
                .WithMany(a => a.AssignmentStudents)
                .HasForeignKey(ast => ast.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssignmentStudent>()
                .HasOne(ast => ast.Student)
                .WithMany(u => u.AssignedAssignments)
                .HasForeignKey(ast => ast.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
