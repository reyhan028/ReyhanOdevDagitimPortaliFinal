using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Repositories
{
    public interface ISubmissionRepository : IRepository<Submission>
    {
        Task<IEnumerable<Submission>> GetSubmissionsWithDetailsAsync();
        Task<Submission?> GetSubmissionWithDetailsAsync(int id);
        Task<IEnumerable<Submission>> GetSubmissionsByAssignmentAsync(int assignmentId);
        Task<IEnumerable<Submission>> GetSubmissionsByStudentAsync(int studentId);
        Task<Submission?> GetStudentSubmissionForAssignmentAsync(int studentId, int assignmentId);
    }

    public class SubmissionRepository : GenericRepository<Submission>, ISubmissionRepository
    {
        public SubmissionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Submission>> GetSubmissionsWithDetailsAsync()
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a!.Course)
                .Include(s => s.Student)
                .OrderByDescending(s => s.SubmissionDate)
                .ToListAsync();
        }

        public async Task<Submission?> GetSubmissionWithDetailsAsync(int id)
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a!.Course)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.SubmissionId == id);
        }

        public async Task<IEnumerable<Submission>> GetSubmissionsByAssignmentAsync(int assignmentId)
        {
            return await _context.Submissions
                .Include(s => s.Student)
                .Where(s => s.AssignmentId == assignmentId)
                .OrderByDescending(s => s.SubmissionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Submission>> GetSubmissionsByStudentAsync(int studentId)
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                    .ThenInclude(a => a!.Course)
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.SubmissionDate)
                .ToListAsync();
        }

        public async Task<Submission?> GetStudentSubmissionForAssignmentAsync(int studentId, int assignmentId)
        {
            return await _context.Submissions
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.AssignmentId == assignmentId);
        }
    }
}
