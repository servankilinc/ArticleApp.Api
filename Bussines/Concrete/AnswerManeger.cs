using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.CommentDto;
using Core.Utilities.Result;
using DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Concrete
{
    public class AnswerManeger : IAnswerService
    {
        private readonly IAnswerDal _dal;

        public AnswerManeger(IAnswerDal dal)
        {
            _dal = dal;
        }


        public IDataResult<int> LikeProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest)
        {
            try
            {
                return _dal.LikeAnswerProcess(answerLikeDislikeRequest);
            }
            catch (Exception)
            {
                return new DataResultError<int>("İşlem başarısız");
            }
        }

        public IDataResult<int> DisLikeProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest)
        {
            try
            {
                return _dal.DislikeAnswerProcess(answerLikeDislikeRequest);
            }
            catch (Exception)
            {
                return new DataResultError<int>("İşlem başarısız");
            }
        }


        public IDataResult<List<AnswerResponseViewModel>> getAnswersByComment(int? userId ,int commentId)
        {
            try
            {
                var data = _dal.GetAnswersByParams(userId, commentId);
                return new DataResultSuccess<List<AnswerResponseViewModel>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<AnswerResponseViewModel>>("Getirilemedi");
            }

        }




        public IResult Add(Answer answer)
        {
            try
            {
                _dal.InsertAnswer(answer);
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
                _dal.DeleteAnswer(id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<Answer>> GetAll()
        {
            try
            {
                var data = _dal.GetAll();
                return new DataResultSuccess<List<Answer>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<Answer>>("Getirilemedi");
            }
        }


        public IDataResult<Answer> GetById(int id)
        {
            try
            {
                var data = _dal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<Answer>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<Answer>("Getirilemedi");
            }
        }

        public IResult Update(Answer answer)
        {
            try
            {
                _dal.Update(answer);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }

    }
}
