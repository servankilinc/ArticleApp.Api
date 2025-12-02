using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.CommentDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICommentService _commentService;


        public CommentController(IMapper mapper, ICommentService commentService)
        {
            _mapper = mapper;
            _commentService = commentService;
        }







        [HttpPost("likeComment")]
        public IActionResult LikeComment(CommentLikeDislikeRequest commentLikeDislikeRequest)
        {
            var result_like = _commentService.LikeProcess(commentLikeDislikeRequest);

            if (!result_like.Success)
            {
                return BadRequest(result_like.Message);
            }

            return Ok(result_like);
        }


        [HttpPost("dislikeComment")]
        public IActionResult DislikeComment(CommentLikeDislikeRequest commentLikeDislikeRequest)
        {
            var result_dislike = _commentService.DisLikeProcess(commentLikeDislikeRequest);

            if (!result_dislike.Success)
            {
                return BadRequest(result_dislike.Message);
            }

            return Ok(result_dislike);
        }


        [HttpGet("GetCommentsByArticle")]
        public IActionResult GetCommentsByArticle(int? userId, int artcileId)
        {
            var result= _commentService.GetCommentsByArticle(userId, artcileId);
            if (!result.Success)
            {
                return BadRequest(result.Message);
            }
            return Ok(result.Data);
        }

        [HttpPost("Insert")]
        public IActionResult Insert(CommentRequest commentRequest)
        {
            var result_addComment = _commentService.Add(_mapper.Map<Comment>(commentRequest));
            if (!result_addComment.Success)
            {
                return BadRequest(result_addComment.Message);
            } 
            return Ok(result_addComment);
        }


        [HttpDelete("Delete")]
        public IActionResult Delete(int commentId)
        {
            var result_deleteComment = _commentService.Delete(commentId);
            if (!result_deleteComment.Success)
            {
                return BadRequest(result_deleteComment.Message);
            }

            return Ok(result_deleteComment);
        }
    }
}
