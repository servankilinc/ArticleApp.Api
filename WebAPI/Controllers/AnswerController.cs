using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.Article;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IAnswerService _answerService;


        public AnswerController(IMapper mapper, IAnswerService answerService)
        {
            _mapper = mapper;
            _answerService= answerService;
        }







        [HttpPost("likeAnswer")]
        public IActionResult LikeAnswer(AnswerLikeDislikeRequest answerLikeDislikeRequest)
        {
            var result_like = _answerService.LikeProcess(answerLikeDislikeRequest);

            if (!result_like.Success)
            {
                return BadRequest(result_like.Message);
            }

            return Ok(result_like);
        }


        [HttpPost("dislikeAnswer")]
        public IActionResult DislikeAnswer(AnswerLikeDislikeRequest answerLikeDislikeRequest)
        {
            var result_dislike = _answerService.DisLikeProcess(answerLikeDislikeRequest);

            if (!result_dislike.Success)
            {
                return BadRequest(result_dislike.Message);
            }

            return Ok(result_dislike);
        } 



        [HttpGet("getAnswerByComment")]
        public IActionResult GetAnswerByComment(int? userId, int commentId)
        {
            var result_getAnswers = _answerService.getAnswersByComment(userId, commentId);
            if (!result_getAnswers.Success)
            {
                return BadRequest(result_getAnswers.Message);
            }

            return Ok(result_getAnswers.Data);
        }


        [HttpPost("add")]
        public IActionResult Insert(AnswerRequest answerRequest)
        {
            var result_addAnswer = _answerService.Add(_mapper.Map<Answer>(answerRequest));
            if (!result_addAnswer.Success)
            {
                return BadRequest(result_addAnswer.Message);
            }

            return Ok(result_addAnswer);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int answerId)
        {
            var result_deleteAnswer = _answerService.Delete(answerId);
            if (!result_deleteAnswer.Success)
            {
                return BadRequest(result_deleteAnswer.Message);
            }

            return Ok(result_deleteAnswer);
        }

    }
}
