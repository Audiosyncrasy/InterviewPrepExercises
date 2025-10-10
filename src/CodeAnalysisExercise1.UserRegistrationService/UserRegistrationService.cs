using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection.Metadata.Ecma335;

namespace CodeAnalysisExercise1.UserRegistrationService
{
    public class UserRegistrationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileLogger _logger;
        private readonly IEmailService _emailService;

        public UserRegistrationService(ApplicationDbContext context, IFileLogger logger, IEmailService emailService)
        {
            _context = context;
            _logger = logger;
            _emailService = emailService;
        }

        public async Task<bool> RegisterUser(string email, string password, string firstName, string lastName)
        {
            // Note: The input validation checks could be combined into a single helper method for cleaner code and reusability.
            // Security: 1. Check for null or empty input values
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                _logger.Log("Email address, password, first name, or last name cannot be empty");
                return false;
            }

            // Security: 2. Validate the email format
            if (!email.ToLower().Contains("@") || !email.ToLower().Contains("."))
            {
                _logger.Log("Invalid email format");
                return false;
            }

            // Security: 3. Password should be at least 8 characters long
            if (password.Length < 8)
            {
                _logger.Log("Password must be at least 8 characters long");
                return false;
            }

            // Security: 4. Passwords should not be stored in plain text. Hash and salt the password.
            // Hashing logic is omitted for brevity, and we shouldn't be doing this ourselves anyway. We should use a library.

            // Code Quality: 4. Missing error handling when checking if user already exists.
            // Check if user already exists
            try {
                var existingUser = await _context.Users
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    return false;
                }
            } catch (Exception ex) {
                _logger.Log($"Error checking for existing user: {ex.Message}");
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

            // Code Quality: 1. Use DI for email service
            // Code Quality: 3. EmailService is mocked here. The real thing should be async and have error handling.
            // Code Quality: 5. No error handling for email sending
            // Send welcome email
            try
            {
                _emailService.SendEmail(email, "Welcome!", "Thanks for registering!");
                _logger.Log("Welcome email sent successfully)");
            }
            catch (Exception ex)
            {
                _logger.Log($"Error sending welcome email: {ex.Message}");
            }

            // Code Quality: 2. Use DI for logger service
            // Log the registration
            _logger.Log($"User {email} registered at {DateTime.Now}");

            return true;
        }
    }
}
