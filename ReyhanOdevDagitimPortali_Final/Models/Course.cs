using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReyhanOdevDagitimPortali.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ders Adı")]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ders kodu zorunludur.")]
        [StringLength(20)]
        [Display(Name = "Ders Kodu")]
        public string CourseCode { get; set; } = string.Empty;

        [Display(Name = "Öğretmen")]
        public int? TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public virtual AppUser? Teacher { get; set; }

        public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
