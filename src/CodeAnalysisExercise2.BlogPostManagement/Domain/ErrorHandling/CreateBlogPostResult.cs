namespace CodeAnalysisExercise2.BlogPostManagement.Domain.ErrorHandling
{
    public class CreateBlogPostResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        public static CreateBlogPostResult Ok() => new CreateBlogPostResult { Success = true };
        public static CreateBlogPostResult Fail(string message) => new CreateBlogPostResult { Success = false, ErrorMessage = message };
    }
}
