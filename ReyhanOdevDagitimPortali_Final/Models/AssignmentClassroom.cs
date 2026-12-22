using System.ComponentModel.DataAnnotations.Schema;

namespace ReyhanOdevDagitimPortali.Models
{
    /// <summary>
    /// Bir ödevin birden fazla sınıfa atanabilmesi için Ara Tablo (Many-to-Many)
    /// </summary>
    public class AssignmentClassroom
    {
        public int AssignmentId { get; set; }

        [ForeignKey("AssignmentId")]
        public virtual Assignment? Assignment { get; set; }

        public int ClassroomId { get; set; }

        [ForeignKey("ClassroomId")]
        public virtual Classroom? Classroom { get; set; }
    }
}
