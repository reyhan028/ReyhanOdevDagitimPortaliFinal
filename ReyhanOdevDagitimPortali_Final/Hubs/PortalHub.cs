using Microsoft.AspNetCore.SignalR;

namespace ReyhanOdevDagitimPortali.Hubs
{
    public class PortalHub : Hub
    {
        public async Task SendSubmissionNotification(string studentName, string assignmentTitle)
        {
            await Clients.All.SendAsync("ReceiveSubmissionNotification", studentName, assignmentTitle, DateTime.Now.ToString("HH:mm:ss"));
        }

        public async Task SendAssignmentNotification(string title, string courseName)
        {
            await Clients.All.SendAsync("ReceiveAssignmentNotification", title, courseName, DateTime.Now.ToString("HH:mm:ss"));
        }
    }
}
