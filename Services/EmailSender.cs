using Microsoft.AspNetCore.Identity.UI.Services;

namespace ASP.NET_Core_Authentication // <-- match your project namespace
{
    public class EmailSender : IEmailSender
    {
        // For this class, we don't need real email sending.
        // Just complete the task so Identity is happy.
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // You could log this if you want:
            // Console.WriteLine($"Email to {email}: {subject} - {htmlMessage}");
            return Task.CompletedTask;
        }
    }
}
