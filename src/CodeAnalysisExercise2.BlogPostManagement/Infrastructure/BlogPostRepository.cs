using CodeAnalysisExercise2.BlogPostManagement.Domain;
using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;
using CodeAnalysisExercise2.BlogPostManagement.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CodeAnalysisExercise2.BlogPostManagement.Infrastructure
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly BlogDbContext _context;

        public BlogPostRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task AddBlogPostAsync(BlogPost blogPost)
        {
            await _context.BlogPosts.AddAsync(blogPost);
        }
    }
}
