using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain
{
    public interface IBlogPostRepository
    {
        public Task AddBlogPostAsync(BlogPost blogPost);
    }
}
