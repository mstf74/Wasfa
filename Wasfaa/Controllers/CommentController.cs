using Application.Dtos.Comment;
using Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wasfa.Helpers;

namespace Wasfa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly IValidator<CommentRequestDto> _validator;

        public CommentController(
            IValidator<CommentRequestDto> validator,
            ICommentService commentService
        )
        {
            _validator = validator;
            _commentService = commentService;
        }

        [HttpPost]
        public async Task<IActionResult> Add(CommentRequestDto comment)
        {
            var userId = UserClaims.GetUserId(User);
            comment.UserId = userId;
            var validationResult =await _validator.ValidateAsync(comment);
            if (!validationResult.IsValid)
            {
                var validationErrors = new ValidationProblemDetails(
                    validationResult.ToDictionary()
                );
                return BadRequest(validationErrors);
            }
            var result = await _commentService.Add(comment);
            if (!result.Success)
            {
                var errors = CreateVaidationErrorDetails.Create("Comment", result.Errors);
                return BadRequest(errors);
            }
            return Created(Request.Path.ToString(), result.Data);
        }

        [HttpPut("{id}/{newComment}")]
        public async Task<IActionResult> Update(int id, string newComment)
        {
            var userId = UserClaims.GetUserId(User);
            var comment = new CommentRequestDto() { UserId = userId, CommentText = newComment };
            var result = await _commentService.Update(id, comment);
            if (!result.Success)
            {
                var errors = CreateVaidationErrorDetails.Create("Comment", result.Errors);
                return BadRequest(errors);
            }
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = UserClaims.GetUserId(User);
            var result = await _commentService.Delete(id, userId);
            if (!result.Success)
            {
                var errors = CreateVaidationErrorDetails.Create("Comment", result.Errors);
                return BadRequest(errors);
            }
            return NoContent();
        }
    }
}
