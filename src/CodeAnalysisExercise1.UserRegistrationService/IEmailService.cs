namespace CodeAnalysisExercise1.UserRegistrationService
{
    public interface IEmailService
    {
        public void SendEmail(string to, string subject, string body);
    }
}
