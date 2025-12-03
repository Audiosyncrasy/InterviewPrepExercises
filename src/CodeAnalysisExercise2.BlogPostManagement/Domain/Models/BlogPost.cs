using System.ComponentModel.DataAnnotations.Schema;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishedDate { get; set; }

        [ForeignKey("AuthorId")]
        public User User { get; set; }
    }
}
