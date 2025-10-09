namespace CodeAnalysisExercise1.UserRegistrationService
{
    public class EmailService : IEmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            // Simulated email sending
            Console.WriteLine($"Email sent to {to}: {subject}");
        }
    }
}
