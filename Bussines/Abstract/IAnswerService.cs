using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.Article;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface IAnswerService
    {
        IDataResult<int> LikeProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest);
        IDataResult<int> DisLikeProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest);

        IDataResult<List<AnswerResponseViewModel>> getAnswersByComment(int? userId, int commentId);

        IDataResult<List<Answer>> GetAll();
        IDataResult<Answer> GetById(int id);
        IResult Add(Answer answer);
        IResult Delete(int id); 
    }
}
