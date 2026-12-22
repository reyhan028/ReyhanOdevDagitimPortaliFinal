using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Repositories
{
    public interface IClassroomRepository : IRepository<Classroom>
    {
        Task<IEnumerable<Classroom>> GetClassroomsWithDetailsAsync();
    }

    public class ClassroomRepository : GenericRepository<Classroom>, IClassroomRepository
    {
        public ClassroomRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Classroom>> GetClassroomsWithDetailsAsync()
        {
            return await _context.Classrooms
                .Include(c => c.Students)
                .Include(c => c.AssignmentClassrooms)
                .OrderBy(c => c.ClassName)
                .ToListAsync();
        }
    }
}
