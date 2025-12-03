using CodeAnalysisExercise2.BlogPostManagement.Domain;
using CodeAnalysisExercise2.BlogPostManagement.Domain.ErrorHandling;
using CodeAnalysisExercise2.BlogPostManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeAnalysisExercise2.BlogPostManagement
{
    public class BlogService
    {
        private readonly IUnitOfwork _unitOfWork;

        public BlogService(IUnitOfwork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateBlogPostResult> CreateBlogPost(int authorId, string title, string content, List<string> tagNames)
        {
            if (!await _unitOfWork.Users.UserExistsAsync(authorId))
                return CreateBlogPostResult.Fail("Author does not exist");

            if (string.IsNullOrWhiteSpace(title))
                return CreateBlogPostResult.Fail("Title cannot be empty");

            if (string.IsNullOrWhiteSpace(content))
                return CreateBlogPostResult.Fail("Blog content cannot be empty");

            // TODO: Implement error handling and try/catch
            var post = new BlogPost
            {
                AuthorId = authorId,
                Title = title,
                Content = content,
                PublishedDate = DateTime.UtcNow
            };

            _unitOfWork.BlogPosts.AddBlogPost(post);

            // Handle tags
            foreach (var tagName in tagNames)
            {
                Tag? tag;
                if (!await _unitOfWork.Tags.ExistsByNameAsync(tagName))
                {
                    tag = new Tag { Name = tagName };
                    _unitOfWork.Tags.Add(tag);
                }
                else
                {
                    tag = await _unitOfWork.Tags.GetByNameAsync(tagName);
                    if (tag == null)
                        return CreateBlogPostResult.Fail($"Tag '{tagName}' not found");
                }

                // Create post-tag relationship
                var postTag = new PostTag
                {
                    Post = post,
                    Tag = tag
                };
                _unitOfWork.PostTags.Add(postTag);
            }

            await _unitOfWork.SaveChangesAsync();
            return CreateBlogPostResult.Ok();
        }
    }
}
