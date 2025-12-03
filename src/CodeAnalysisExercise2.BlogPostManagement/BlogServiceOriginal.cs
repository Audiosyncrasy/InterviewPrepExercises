using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;
using CodeAnalysisExercise2.BlogPostManagement.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CodeAnalysisExercise2.BlogPostManagement
{
    public class BlogServiceOriginal
    {
        private readonly BlogDbContext _context;

        public BlogServiceOriginal(BlogDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateBlogPost(int authorId, string title, string content, List<string> tagNames)
        {
            // Verify author exists
            var author = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == authorId);

            if (author == null)
                return false;

            // Create the blog post
            var post = new BlogPost
            {
                AuthorId = authorId,
                Title = title,
                Content = content,
                PublishedDate = DateTime.UtcNow
            };

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();

            // Handle tags
            foreach (var tagName in tagNames)
            {
                // Check if tag exists
                var existingTag = await _context.Tags
                    .FirstOrDefaultAsync(t => t.Name == tagName);

                Tag tag;
                if (existingTag == null)
                {
                    // Create new tag
                    tag = new Tag { Name = tagName };
                    _context.Tags.Add(tag);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    tag = existingTag;
                }

                // Create post-tag relationship
                var postTag = new PostTag
                {
                    PostId = post.Id,
                    TagId = tag.Id
                };
                _context.PostTags.Add(postTag);
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
