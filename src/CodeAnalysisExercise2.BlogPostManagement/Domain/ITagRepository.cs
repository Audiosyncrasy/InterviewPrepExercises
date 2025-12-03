using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface ITagRepository
    {
        Task<bool> ExistsByNameAsync(string tagName);
        Task AddAsync(Tag tag);
        Task AddByNameAsync(string tagName);
        Task<Tag> GetByNameAsync(string tagName);
    }
}
