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

        public void Add(Tag tag)
        {
            _context.Tags.Add(tag);
        }

        public Task<Tag?> GetByNameAsync(string tagName)
        {
            return _context.Tags.FirstOrDefaultAsync(t => t.Name == tagName);
        }

        public async Task<bool> ExistsByNameAsync(string tagName)
        {
            return await _context.Tags.AnyAsync(t => t.Name == tagName);
        }
    }
}
