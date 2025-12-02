using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.CommentDto;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IAnswerDal : IRepository<Answer>
    {
        List<AnswerResponseViewModel> GetAnswersByParams(int? userId, int commentId);

        IResult InsertAnswer(Answer answer);
        IResult DeleteAnswer(int answerId);

        IDataResult<int> LikeAnswerProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest);
        IDataResult<int> DislikeAnswerProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest);
    }
}
