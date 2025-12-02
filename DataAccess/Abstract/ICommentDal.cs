using Core.DataAccess;
using Core.Entity;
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
    public interface ICommentDal:IRepository<Comment>
    {

        List<CommentResponseViewModel> GetAllByParams(int? userId, int articleId);

        IResult InsertComment(Comment comment);
        IResult DeleteComment(int commentId);

        IDataResult<int> LikeCommentProcess(CommentLikeDislikeRequest commentLikeDislikeRequest);
        IDataResult<int> DislikeCommentProcess(CommentLikeDislikeRequest commentLikeDislikeRequest);
    }
}
