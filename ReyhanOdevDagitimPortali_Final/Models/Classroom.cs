using System.ComponentModel.DataAnnotations;

namespace ReyhanOdevDagitimPortali.Models
{
    public class Classroom
    {
        [Key]
        public int ClassroomId { get; set; }

        [Required(ErrorMessage = "Sınıf adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Sınıf Adı")]
        public string ClassName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bölüm / Program adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Bölüm")]
        public string Department { get; set; } = "Bilgisayar Programcılığı";

        [StringLength(20)]
        [Display(Name = "Akademik Yıl")]
        public string AcademicYear { get; set; } = "2025-2026";

        public virtual ICollection<AssignmentClassroom> AssignmentClassrooms { get; set; } = new List<AssignmentClassroom>();
        public virtual ICollection<AppUser> Students { get; set; } = new List<AppUser>();
    }
}
