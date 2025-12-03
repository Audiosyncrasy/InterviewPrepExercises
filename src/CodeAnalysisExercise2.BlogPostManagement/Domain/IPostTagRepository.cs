using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface IPostTagRepository
    {
        Task AddAsync(PostTag postTag);
    }
}
