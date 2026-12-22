using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalAssignments { get; set; }
        public int TotalCourses { get; set; }
        public int TotalStudents { get; set; }
        public int TotalSubmissions { get; set; }
        public int PendingSubmissions { get; set; }

        public IEnumerable<Assignment> RecentAssignments { get; set; } = new List<Assignment>();
        public IEnumerable<Submission> RecentSubmissions { get; set; } = new List<Submission>();
    }
}
