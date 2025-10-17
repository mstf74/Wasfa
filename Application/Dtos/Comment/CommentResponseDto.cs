namespace Application.Dtos.Comment
{
    public class CommentResponseDto : CommentRequestDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; }
    }
}
