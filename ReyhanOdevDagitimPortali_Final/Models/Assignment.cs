using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReyhanOdevDagitimPortali.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required(ErrorMessage = "Ödev başlığı zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Ödev Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ödev açıklaması zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Son teslim tarihi zorunludur.")]
        [Display(Name = "Son Teslim Tarihi")]
        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(7);

        [Required(ErrorMessage = "Lütfen bir ders seçiniz.")]
        [Display(Name = "Ders")]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        [Required]
        [Display(Name = "Ödevi Veren")]
        public int TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public virtual AppUser? Teacher { get; set; }

        [Display(Name = "Ek Dosya")]
        public string? AttachmentPath { get; set; }

        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
        public virtual ICollection<AssignmentClassroom> AssignmentClassrooms { get; set; } = new List<AssignmentClassroom>();
        public virtual ICollection<AssignmentStudent> AssignmentStudents { get; set; } = new List<AssignmentStudent>();
    }
}
