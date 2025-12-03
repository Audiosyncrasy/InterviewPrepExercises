using CodeAnalysisExercise2.BlogPostManagement.Domain;
using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;
using CodeAnalysisExercise2.BlogPostManagement.Infrastructure.Context;

namespace CodeAnalysisExercise2.BlogPostManagement.Infrastructure
{
    public class PostTagRepository : IPostTagRepository
    {
        private readonly BlogDbContext _context;

        public PostTagRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PostTag postTag)
        {
            await _context.PostTags.AddAsync(postTag);
        }
    }
}
