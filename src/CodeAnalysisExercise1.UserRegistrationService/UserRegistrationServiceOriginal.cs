using Microsoft.EntityFrameworkCore;

namespace CodeAnalysisExercise1.UserRegistrationService
{
    public class UserRegistrationServiceOriginal
    {
        private readonly ApplicationDbContext _context;

        public UserRegistrationServiceOriginal(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RegisterUser(string email, string password, string firstName, string lastName)
        {
            // Check if user already exists
            var existingUser = await _context.Users
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                return false;
            }

            // Create new user
            var user = new User
            {
                Email = email,
                Password = password,
                FirstName = firstName,
                LastName = lastName,
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Send welcome email
            var emailService = new EmailService();
            emailService.SendEmail(email, "Welcome!", "Thanks for registering!");

            // Log the registration
            var logger = new FileLogger();
            logger.Log($"User {email} registered at {DateTime.Now}");

            return true;
        }
    }
}
