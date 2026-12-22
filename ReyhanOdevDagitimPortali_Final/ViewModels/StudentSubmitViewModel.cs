using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ReyhanOdevDagitimPortali.ViewModels
{
    public class StudentSubmitViewModel
    {
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public DateTime Deadline { get; set; }

        [Required(ErrorMessage = "Lütfen ödev dosyanızı seçiniz.")]
        [Display(Name = "Ödev Dosyası (PDF, ZIP, DOCX vb.)")]
        public IFormFile? SubmissionFile { get; set; }

        [StringLength(500)]
        [Display(Name = "Öğrenci Notu (İsteğe Bağlı)")]
        public string? StudentNote { get; set; }
    }
}
