using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface IUserRepository
    {
        Task<bool> UserExistsAsync(int userId);
    }
}
