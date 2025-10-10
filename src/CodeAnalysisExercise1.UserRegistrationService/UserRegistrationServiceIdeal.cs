using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection.Metadata.Ecma335;

namespace CodeAnalysisExercise1.UserRegistrationService
{
    // IPasswordHasher.cs
    public interface IPasswordHasher
    {
        string HashPassword(string password);
    }

    // IUserRepository.cs
    public interface IUserRepository
    {
        Task<bool> UserExistsAsync(string email);
        Task CreateUserAsync(User user);
    }

    // UserRepository.cs
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email); // Performance: AnyAsync is more efficient than FirstOrDefaultAsync for existence checks
        }

        public async Task CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }

    // RegistrationResult.cs
    public class RegistrationResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        public static RegistrationResult Ok() => new RegistrationResult { Success = true };
        public static RegistrationResult Fail(string message) => new RegistrationResult { Success = false, ErrorMessage = message };
    }

    // UserRegistrationServiceIdeal.cs
    public class UserRegistrationServiceIdeal
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailServiceIdeal _emailService;
        private readonly ILogger<UserRegistrationServiceIdeal> _logger;
        private readonly IPasswordHasher _passwordHasher;

        public UserRegistrationServiceIdeal(
            IUserRepository userRepository,
            IEmailServiceIdeal emailService,
            ILogger<UserRegistrationServiceIdeal> logger,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _logger = logger;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegistrationResult> RegisterUserAsync(string email, string password, string firstName, string lastName)
        {
            // Normalize email early to ensure case-insensitive comparison and consistent storage
            email = email?.Trim().ToLowerInvariant();

            // Normalize names
            firstName = firstName?.Trim();
            lastName = lastName?.Trim();

            // Input validation
            if (string.IsNullOrWhiteSpace(email))
                return RegistrationResult.Fail("Email is required");

            if (string.IsNullOrWhiteSpace(password))
                return RegistrationResult.Fail("Password is required");

            if (string.IsNullOrWhiteSpace(firstName))
                return RegistrationResult.Fail("First name is required");

            if (string.IsNullOrWhiteSpace(lastName))
                return RegistrationResult.Fail("Last name is required");

            // Email validation using proper regex
            var emailRegex = new System.Text.RegularExpressions.Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(email))
                return RegistrationResult.Fail("Invalid email format");

            // Password strength validation
            if (password.Length < 8)
                return RegistrationResult.Fail("Password must be at least 8 characters");

            try
            {
                // Check if user exists (email is already normalized, so comparison is consistent)
                if (await _userRepository.UserExistsAsync(email))
                {
                    _logger.LogWarning("Registration attempt for existing email: {Email}", email);
                    return RegistrationResult.Fail("User already exists");
                }

                // Hash password
                var hashedPassword = _passwordHasher.HashPassword(password);

                // Create user
                var user = new User
                {
                    Email = email, // Stored in normalized (lowercase) format
                    Password = hashedPassword, // Store hashed password
                    FirstName = firstName,
                    LastName = lastName,
                    CreatedDate = DateTime.UtcNow // Use UTC for consistency
                };

                await _userRepository.CreateUserAsync(user);

                // Send welcome email (fire and forget, don't block registration)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendEmailAsync(email, "Welcome!", "Thanks for registering!");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to send welcome email to {Email}", email);
                    }
                });

                _logger.LogInformation("User registered successfully: {Email}", email);
                return RegistrationResult.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for {Email}", email);
                return RegistrationResult.Fail("An error occurred during registration");
            }
        }
    }

    // Updated interfaces
    public interface IEmailServiceIdeal
    {
        Task SendEmailAsync(string to, string subject, string body);
    }

    public interface ILogger<T>
    {
        void LogInformation(string message, params object[] args);
        void LogWarning(string message, params object[] args);
        void LogError(Exception ex, string message, params object[] args);
    }
}
