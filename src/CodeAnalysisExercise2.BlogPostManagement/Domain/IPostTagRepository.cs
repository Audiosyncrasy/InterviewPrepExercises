using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface IPostTagRepository
    {
        void Add(PostTag postTag);
    }
}
