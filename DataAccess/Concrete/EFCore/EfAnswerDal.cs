using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.User;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using Core.Utilities.Result;
using Microsoft.EntityFrameworkCore;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.CommentDto;

namespace DataAccess.Concrete.EFCore
{
    public class EfAnswerDal : EfRepositoryBase<Answer, DBContextBase>, IAnswerDal
    {
        public List<AnswerResponseViewModel> GetAnswersByParams(int? userId, int commentId)
        {
            using (var context = new DBContextBase())
            {


                List<AnswerResponseViewModel> data = context.Answers.Where(answer => answer.CommentId== commentId)
                    .Select(a =>
                        new AnswerResponseViewModel()
                        {
                            Answer = new AnswerResponse()
                            {
                                Id = a.Id,
                                CommentId = a.CommentId,
                                Content = a.Content,
                                CountLike = a.CountLike,
                                CountDisLike = a.CountDisLike,
                                Date = a.Date,
                                UserId = a._UserId
                            },
                            User = context.Users.Where(u => u.Id == a._UserId).Select(u => new UserResponseIntro()
                            {
                                Id = u.Id,
                                DateOfJoin = u.DateOfJoin,
                                EmailAddress = u.EmailAddress,
                                Name = u.Name,
                                ProfileImage = u.ProfileImage,
                            }).FirstOrDefault(),
                            UserLiked = userId != null ? a.User_Answer_Likes.Any(ual => ual.UserId == userId) : false,
                            UserDisLiked = userId != null ? a.User_Answer_DisLikes.Any(uad => uad.UserId == userId) : false,

                        }).ToList(); 
                return data;
            }
        }

        public IResult InsertAnswer(Answer answer)
        {
            using (var context = new DBContextBase())
            {
                try
                {
                    var addedEntity = context.Entry(answer);
                    addedEntity.State = EntityState.Added;

                    Comment relatedComment = context.Comments.FirstOrDefault(c => c.Id == answer.CommentId);

                    //relatedComment.Article.CountComment += 1;
                    relatedComment.CountAnswer += 1;
                    context.SaveChanges();
                    return new ResultSuccess("Cevap başarıyla kaydedildi");
                }
                catch (Exception)
                {

                    return new ResultError("Cevap kaydedilemedi");
                } 

            }
        }

        public IResult DeleteAnswer(int answerId)
        {
            using (var context = new DBContextBase())
            {
                try
                {
                    var deletedAnswer = context.Set<Answer>().Where(a=>a.Id == answerId).SingleOrDefault();
                    Comment relatedComment = context.Comments.FirstOrDefault(c => c.Id == deletedAnswer.CommentId);

                    context.Remove(deletedAnswer);
                    relatedComment.CountAnswer -= 1;
                    context.SaveChanges();
                    return new ResultSuccess("Silindi");

                }
                catch (Exception)
                {

                    return new ResultError("Silme işlemi gerçekleştirilemedi");
                }
            }
        }


        public IDataResult<int> LikeAnswerProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest)
        {
            using (var context = new DBContextBase())
            {
                try
                {

                    Answer relatedAnswer = context.Answers.FirstOrDefault(c => c.Id == answerLikeDislikeRequest.AnswerId);


                    bool userLikedBefore = context.User_Answer_Likes.Any(ual => ual.UserId == answerLikeDislikeRequest.UserId && ual.AnwserId == answerLikeDislikeRequest.AnswerId);


                    if (userLikedBefore)
                    {
                        var relation = context.Set<User_Answer_Like>().Where(ual => ual.AnwserId == answerLikeDislikeRequest.AnswerId && ual.UserId == answerLikeDislikeRequest.UserId).SingleOrDefault();
                        if (relation != null)
                        { 
                            context.Remove(relation);
                            relatedAnswer.CountLike -= 1;
                            context.SaveChanges();
                            return new DataResultSuccess<int>(2, "Beğeni geri alındı");
                        }
                        return new DataResultError<int>("İşlem gerçekleştirilemedi");
                    }
                 
                    bool userDisLikedBefore = context.User_Answer_DisLikes.Any(uad => uad.UserId == answerLikeDislikeRequest.UserId && uad.AnwserId == answerLikeDislikeRequest.AnswerId);

                    if (userDisLikedBefore)
                    {
                        var relation = context.Set<User_Answer_DisLike>().Where(uad => uad.AnwserId == answerLikeDislikeRequest.AnswerId && uad.UserId == answerLikeDislikeRequest.UserId).SingleOrDefault();
                        if (relation != null)
                        {
                            context.Remove(relation);
                            relatedAnswer.CountDisLike -= 1;
                        }
                    }



                    var newRelation = new User_Answer_Like
                    {
                        AnwserId = answerLikeDislikeRequest.AnswerId,
                        UserId = answerLikeDislikeRequest.UserId
                    };

                    context.User_Answer_Likes.Add(newRelation);
                    relatedAnswer.CountLike += 1;
                    context.SaveChanges();

                    return new DataResultSuccess<int>(1, "Beğeni işlemi başarılı");
                }
                catch (Exception)
                {

                    return new DataResultError<int>("İşlem gerçekleştirilemedi");
                }
            }
        }
        public IDataResult<int> DislikeAnswerProcess(AnswerLikeDislikeRequest answerLikeDislikeRequest)
        {
            using (var context = new DBContextBase())
            {
                try
                {

                    Answer relatedAnswer = context.Answers.FirstOrDefault(c => c.Id == answerLikeDislikeRequest.AnswerId);


                    bool userDislikedBefore = context.User_Answer_DisLikes.Any(uad => uad.UserId == answerLikeDislikeRequest.UserId && uad.AnwserId == answerLikeDislikeRequest.AnswerId);


                    if (userDislikedBefore)
                    {
                        var relation = context.Set<User_Answer_DisLike>().Where(uad => uad.AnwserId == answerLikeDislikeRequest.AnswerId && uad.UserId == answerLikeDislikeRequest.UserId).SingleOrDefault();
                        if (relation != null)
                        {
                            context.Remove(relation);
                            relatedAnswer.CountDisLike -= 1;
                            context.SaveChanges();
                            return new DataResultSuccess<int>(2, "Dislike geri alındı");
                        }
                        return new DataResultError<int>("İşlem gerçekleştirilemedi");
                    }

                    bool userLikedBefore = context.User_Answer_Likes.Any(ual => ual.UserId == answerLikeDislikeRequest.UserId && ual.AnwserId == answerLikeDislikeRequest.AnswerId);

                    if (userLikedBefore)
                    {
                        var relation = context.Set<User_Answer_Like>().Where(ual => ual.AnwserId == answerLikeDislikeRequest.AnswerId && ual.UserId == answerLikeDislikeRequest.UserId).SingleOrDefault();
                        if (relation != null)
                        {
                            context.Remove(relation);
                            relatedAnswer.CountLike -= 1;
                        }
                    }



                    var newRelation = new User_Answer_DisLike
                    {
                        AnwserId = answerLikeDislikeRequest.AnswerId,
                        UserId = answerLikeDislikeRequest.UserId
                    };

                    context.User_Answer_DisLikes.Add(newRelation);
                    relatedAnswer.CountDisLike += 1;
                    context.SaveChanges();

                    return new DataResultSuccess<int>(1, "İşlem başarılı");

                }
                catch (Exception)
                {

                    return new DataResultError<int>("İşlem gerçekleştirilemedi");
                }
            }
        }


    }
}
