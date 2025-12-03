using CodeAnalysisExercise2.BlogPostManagement.Domain;
using CodeAnalysisExercise2.BlogPostManagement.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace CodeAnalysisExercise2.BlogPostManagement.Infrastructure
{
    public class UnitOfWork : IUnitOfwork
    {
        private readonly BlogDbContext _context;

        public UnitOfWork(BlogDbContext context)
        {
            _context = context;

            Users = new UserRepository(_context);
            BlogPosts = new BlogPostRepository(_context);
            Tags = new TagRepository(_context);
            PostTags = new PostTagRepository(_context);
        }

        public IUserRepository Users { get; }
        public IBlogPostRepository BlogPosts { get; }
        public ITagRepository Tags { get; }
        public IPostTagRepository PostTags { get; }
        
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
