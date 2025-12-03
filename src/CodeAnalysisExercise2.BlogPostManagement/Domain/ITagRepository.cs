using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface ITagRepository
    {
        Task<bool> ExistsByNameAsync(string tagName);
        void Add(Tag tag);
        Task<Tag?> GetByNameAsync(string tagName);
    }
}
