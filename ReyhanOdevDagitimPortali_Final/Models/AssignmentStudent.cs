using System.ComponentModel.DataAnnotations.Schema;

namespace ReyhanOdevDagitimPortali.Models
{
    /// <summary>
    /// Bir ödevin tek tek seçilen öğrencilere atanabilmesi için Ara Tablo (Many-to-Many)
    /// </summary>
    public class AssignmentStudent
    {
        public int AssignmentId { get; set; }

        [ForeignKey("AssignmentId")]
        public virtual Assignment? Assignment { get; set; }

        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public virtual AppUser? Student { get; set; }
    }
}
