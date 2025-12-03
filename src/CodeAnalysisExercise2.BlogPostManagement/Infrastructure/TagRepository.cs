using CodeAnalysisExercise2.BlogPostManagement.Domain;
using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;
using CodeAnalysisExercise2.BlogPostManagement.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CodeAnalysisExercise2.BlogPostManagement.Infrastructure
{
    public class TagRepository : ITagRepository
    {
        private readonly BlogDbContext _context;

        public TagRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Tag tag)
        {
            await _context.Tags.AddAsync(tag);
        }

        public async Task AddByNameAsync(string tagName)
        {
            var tag = new Tag() { Name = tagName };

            await _context.Tags.AddAsync(tag);
        }

        public Task<Tag> GetByNameAsync(string tagName)
        {
            return _context.Tags.FirstAsync(t => t.Name == tagName);
        }

        public async Task<bool> ExistsByNameAsync(string tagName)
        {
            return await _context.Tags.AnyAsync(t => t.Name == tagName);
        }
    }
}
