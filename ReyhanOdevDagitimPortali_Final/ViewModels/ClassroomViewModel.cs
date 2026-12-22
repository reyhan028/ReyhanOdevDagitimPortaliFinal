using System.ComponentModel.DataAnnotations;

namespace ReyhanOdevDagitimPortali.ViewModels
{
    public class ClassroomViewModel
    {
        public int ClassroomId { get; set; }

        [Required(ErrorMessage = "Sınıf adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Sınıf adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Sınıf Adı")]
        public string ClassName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bölüm / Program adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Bölüm")]
        public string Department { get; set; } = "Bilgisayar Programcılığı";

        [StringLength(20)]
        [Display(Name = "Akademik Yıl")]
        public string AcademicYear { get; set; } = "2025-2026";

        public int StudentCount { get; set; }
        public int AssignmentCount { get; set; }
    }
}
