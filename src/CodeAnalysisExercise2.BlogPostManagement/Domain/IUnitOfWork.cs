using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface IUnitOfwork
    {
        IUserRepository Users { get; }
        IBlogPostRepository BlogPosts { get; }
        ITagRepository Tags { get; }
        IPostTagRepository PostTags { get; }

        Task<int> SaveChangesAsync();
    }
}
