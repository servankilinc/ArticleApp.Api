using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.CommentDto;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.Concrete.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Concrete
{
    public class CommentManeger : ICommentService
    {
        private readonly ICommentDal _dal;

        public CommentManeger(ICommentDal dal)
        {
            _dal = dal;
        }


        public IDataResult<int> LikeProcess(CommentLikeDislikeRequest commentLikeDislikeRequest)
        {
            try
            {
                return _dal.LikeCommentProcess(commentLikeDislikeRequest);
            }
            catch (Exception)
            {
                return new DataResultError<int>("İşlem başarısız");
            }
        }

        public IDataResult<int> DisLikeProcess(CommentLikeDislikeRequest commentLikeDislikeRequest)
        {
            try
            {
                return _dal.DislikeCommentProcess(commentLikeDislikeRequest);
            }
            catch (Exception)
            {
                return new DataResultError<int>("İşlem başarısız");
            }
        }

        public IResult Add(Comment comment)
        {
            try
            {
                _dal.InsertComment(comment);
                return new ResultSuccess("Başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Eklenemedi");
            }
        }

        public IResult Delete(int id)
        {
            try
            {
                _dal.DeleteComment(id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<CommentResponseViewModel>> GetCommentsByArticle(int? userId, int articleId)
        {
            try
            {
                var data = _dal.GetAllByParams(userId, articleId);
                return new DataResultSuccess<List<CommentResponseViewModel>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<CommentResponseViewModel>>("Getirilemedi");
            }
        }

        public IDataResult<Comment> GetById(int id)
        {
            try
            {
                var data = _dal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<Comment>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<Comment>("Getirilemedi");
            }
        } 

    }
}
