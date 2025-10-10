namespace CodeAnalysisExercise1.UserRegistrationService
{
    public class FileLogger : IFileLogger
    {
        public void Log(string message)
        {
            // Simulated file logging
            Console.WriteLine($"LOG: {message}");
        }
    }
}
