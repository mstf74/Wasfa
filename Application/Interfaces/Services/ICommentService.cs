using Application.Dtos.Comment;
using Application.Helpers;

namespace Application.Interfaces.Services
{
    public interface ICommentService
    {
        public Task<OperationResult<CommentRequestDto>> Add(CommentRequestDto comment);
        public Task<OperationResult<CommentRequestDto>> Update(int id, CommentRequestDto comment);
        public Task<OperationResult<Object>> Delete(int id, int userId);
    }
}
