using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.CommentDto;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface ICommentService
    {
        IDataResult<int> LikeProcess(CommentLikeDislikeRequest commentLikeDislikeRequest);
        IDataResult<int> DisLikeProcess(CommentLikeDislikeRequest commentLikeDislikeRequest);

        IDataResult<List<CommentResponseViewModel>> GetCommentsByArticle(int? userId, int articleId);
        IDataResult<Comment> GetById(int id);
        IResult Add(Comment comment);
        IResult Delete(int id); 
    }
}