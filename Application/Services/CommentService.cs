using Application.Dtos.Comment;
using Application.Helpers;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;

namespace Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly IGenericRepo<Comment> _repo;
        private readonly IMapper _mapper;

        public CommentService(IGenericRepo<Comment> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<OperationResult<CommentRequestDto>> Add(CommentRequestDto commentDto)
        {
            // ids existance is validated in fluent validation
            if (commentDto is null)
                return OperationResult<CommentRequestDto>.FailureResult(
                    new[] { "no comment entered" }
                );
            var comment = _mapper.Map<Comment>(commentDto);
            var result = await _repo.AddAsync(comment);
            if (!result)
                return OperationResult<CommentRequestDto>.FailureResult(
                    new[] { "couldn't add the comment" }
                );
            return OperationResult<CommentRequestDto>.SuccessResult(commentDto);
        }

        public async Task<OperationResult<CommentRequestDto>> Update(
            int id,
            CommentRequestDto commentDto
        )
        {
            var comment = await _repo.GetByIdAsync(id);
            if (comment is null)
                return OperationResult<CommentRequestDto>.FailureResult(
                    new[] { "no comment found" }
                );
            if (comment.UserId != commentDto.UserId)
                return OperationResult<CommentRequestDto>.FailureResult(
                    new[] { "can't edit other's comments" }
                );
            comment.CommentText = commentDto.CommentText;
            var result = await _repo.UpdateAsync(comment);
            if (!result)
                return OperationResult<CommentRequestDto>.FailureResult(
                    new[] { "Couldn't edit the comment" }
                );
            return OperationResult<CommentRequestDto>.SuccessResult(commentDto);
        }

        public async Task<OperationResult<object>> Delete(int id, int userId)
        {
            var comment = await _repo.GetByIdAsync(id);
            if (comment is null)
                return OperationResult<object>.FailureResult(new[] { "no comment found" });
            if (comment.UserId != userId)
                return OperationResult<object>.FailureResult(
                    new[] { "can't delete other's comments" }
                );
            var result = await _repo.DeleteAsync(id);
            if (!result)
                return OperationResult<object>.FailureResult(
                    new[] { "Couldn't delete the comment" }
                );
            return OperationResult<object>.SuccessResult();
        }
    }
}
