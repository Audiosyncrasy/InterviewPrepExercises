using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeAnalysisExercise2.BlogPostManagement.Infrastructure.Context
{
    public class BlogDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<PostTag> PostTags { get; set; }

        public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }
    }
}
