using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReyhanOdevDagitimPortali.Models
{
    public class AppUser : IdentityUser<int>
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Rol")]
        public UserRole Role { get; set; } = UserRole.Ogrenci;

        [Display(Name = "Sınıf")]
        public int? ClassroomId { get; set; }

        [ForeignKey("ClassroomId")]
        public virtual Classroom? Classroom { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Assignment> GivenAssignments { get; set; } = new List<Assignment>();
        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
        public virtual ICollection<Course> TaughtCourses { get; set; } = new List<Course>();
        public virtual ICollection<AssignmentStudent> AssignedAssignments { get; set; } = new List<AssignmentStudent>();
    }

    public class AppRole : IdentityRole<int>
    {
        public AppRole() : base() { }
        public AppRole(string roleName) : base(roleName) { }
    }
}
