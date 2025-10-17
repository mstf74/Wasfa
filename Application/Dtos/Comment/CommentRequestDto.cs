namespace Application.Dtos.Comment
{
    public class CommentRequestDto
    {
        public int UserId { get; set; }
        public int RecipeId { get; set; }
        public string CommentText { get; set; }
    }
}
