using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Repositories
{
    public interface IAssignmentRepository : IRepository<Assignment>
    {
        Task<IEnumerable<Assignment>> GetAssignmentsWithDetailsAsync();
        Task<Assignment?> GetAssignmentWithDetailsAsync(int id);
        Task<IEnumerable<Assignment>> GetAssignmentsByTeacherAsync(int teacherId);
        Task<IEnumerable<Assignment>> GetAssignmentsByCourseAsync(int courseId);
        Task<IEnumerable<Assignment>> GetAssignmentsByClassroomAsync(int classroomId);
        Task UpdateAssignmentClassroomsAsync(int assignmentId, IEnumerable<int> classroomIds);
        Task UpdateAssignmentStudentsAsync(int assignmentId, IEnumerable<int> studentIds);
    }

    public class AssignmentRepository : GenericRepository<Assignment>, IAssignmentRepository
    {
        public AssignmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsWithDetailsAsync()
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                .Include(a => a.AssignmentClassrooms)
                    .ThenInclude(ac => ac.Classroom)
                .Include(a => a.AssignmentStudents)
                    .ThenInclude(ast => ast.Student)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<Assignment?> GetAssignmentWithDetailsAsync(int id)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                    .ThenInclude(s => s.Student)
                .Include(a => a.AssignmentClassrooms)
                    .ThenInclude(ac => ac.Classroom)
                .Include(a => a.AssignmentStudents)
                    .ThenInclude(ast => ast.Student)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsByTeacherAsync(int teacherId)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Submissions)
                .Include(a => a.AssignmentClassrooms)
                    .ThenInclude(ac => ac.Classroom)
                .Include(a => a.AssignmentStudents)
                    .ThenInclude(ast => ast.Student)
                .Where(a => a.TeacherId == teacherId)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsByCourseAsync(int courseId)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                .Include(a => a.AssignmentClassrooms)
                    .ThenInclude(ac => ac.Classroom)
                .Include(a => a.AssignmentStudents)
                    .ThenInclude(ast => ast.Student)
                .Where(a => a.CourseId == courseId)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assignment>> GetAssignmentsByClassroomAsync(int classroomId)
        {
            return await _context.Assignments
                .Include(a => a.Course)
                .Include(a => a.Teacher)
                .Include(a => a.Submissions)
                .Include(a => a.AssignmentClassrooms)
                    .ThenInclude(ac => ac.Classroom)
                .Include(a => a.AssignmentStudents)
                    .ThenInclude(ast => ast.Student)
                .Where(a => a.AssignmentClassrooms.Any(ac => ac.ClassroomId == classroomId))
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

        public async Task UpdateAssignmentClassroomsAsync(int assignmentId, IEnumerable<int> classroomIds)
        {
            var existing = await _context.AssignmentClassrooms
                .Where(ac => ac.AssignmentId == assignmentId)
                .ToListAsync();

            if (existing.Any())
            {
                _context.AssignmentClassrooms.RemoveRange(existing);
            }

            var newLinks = classroomIds.Distinct().Select(cid => new AssignmentClassroom
            {
                AssignmentId = assignmentId,
                ClassroomId = cid
            });

            await _context.AssignmentClassrooms.AddRangeAsync(newLinks);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAssignmentStudentsAsync(int assignmentId, IEnumerable<int> studentIds)
        {
            var existing = await _context.AssignmentStudents
                .Where(ast => ast.AssignmentId == assignmentId)
                .ToListAsync();

            if (existing.Any())
            {
                _context.AssignmentStudents.RemoveRange(existing);
            }

            var newLinks = studentIds.Distinct().Select(sid => new AssignmentStudent
            {
                AssignmentId = assignmentId,
                StudentId = sid
            });

            await _context.AssignmentStudents.AddRangeAsync(newLinks);
            await _context.SaveChangesAsync();
        }
    }
}
