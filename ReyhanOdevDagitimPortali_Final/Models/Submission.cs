using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReyhanOdevDagitimPortali.Models
{
    public class Submission
    {
        [Key]
        public int SubmissionId { get; set; }

        [Required]
        public int AssignmentId { get; set; }

        [ForeignKey("AssignmentId")]
        public virtual Assignment? Assignment { get; set; }

        [Required]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public virtual AppUser? Student { get; set; }

        [Display(Name = "Teslim Tarihi")]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        [Display(Name = "Dosya Yolu")]
        public string FilePath { get; set; } = string.Empty;

        [Display(Name = "Dosya Adı")]
        public string FileName { get; set; } = string.Empty;

        [Display(Name = "Öğrenci Notu")]
        [StringLength(500)]
        public string? StudentNote { get; set; }

        [Display(Name = "Puan")]
        [Range(0, 100, ErrorMessage = "Puan 0 ile 100 arasında olmalıdır.")]
        public int? Grade { get; set; }

        [Display(Name = "Öğretmen Geri Bildirimi")]
        [StringLength(500)]
        public string? TeacherFeedback { get; set; }
    }
}
