using System.ComponentModel.DataAnnotations;

namespace ReyhanOdevDagitimPortali.ViewModels
{
    public class SubmissionReviewViewModel
    {
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string? StudentNote { get; set; }

        [Required(ErrorMessage = "Puan alanı zorunludur.")]
        [Range(0, 100, ErrorMessage = "Puan 0 ile 100 arasında olmalıdır.")]
        [Display(Name = "Verilen Puan (0-100)")]
        public int? Grade { get; set; }

        [Display(Name = "Öğretmen Geri Bildirimi")]
        [StringLength(500)]
        public string? TeacherFeedback { get; set; }
    }
}
