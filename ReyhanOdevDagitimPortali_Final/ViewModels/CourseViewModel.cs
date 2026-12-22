using System.ComponentModel.DataAnnotations;

namespace ReyhanOdevDagitimPortali.ViewModels
{
    public class CourseViewModel
    {
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ders Adı")]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ders kodu zorunludur.")]
        [StringLength(20)]
        [Display(Name = "Ders Kodu")]
        public string CourseCode { get; set; } = string.Empty;

        [Display(Name = "Öğretim Görevlisi")]
        public int? TeacherId { get; set; }

        public string? TeacherName { get; set; }
        public int AssignmentCount { get; set; }
    }
}
