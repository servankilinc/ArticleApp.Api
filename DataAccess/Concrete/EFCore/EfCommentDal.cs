using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.Answer;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.CommentDto;
using Core.RequestResponseDto.User;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EFCore
{
    public class EfCommentDal : EfRepositoryBase<Comment, DBContextBase>, ICommentDal
    {


        public List<CommentResponseViewModel> GetAllByParams(int? userId, int articleId)
        {
            using (var context = new DBContextBase())
            {

 
                List<CommentResponseViewModel> data  = context.Comments.Where(comment => comment.ArticleId== articleId)
                    .Select(a =>
                        new CommentResponseViewModel()
                        {
                            Comment = new CommentResponse()
                            {
                                ArticleId = a.ArticleId,
                                Content = a.Content,
                                CountAnswer = a.CountAnswer,
                                CountDisLike= a.CountDisLike,
                                CountLike= a.CountLike,
                                Date = a.Date,
                                Id = a.Id,
                                UserId = a._UserId
                            }, 
                            User = context.Users.Where(u=> u.Id == a._UserId).Select( u => new UserResponseIntro() { 
                                Id = u.Id,
                                DateOfJoin = u.DateOfJoin,
                                EmailAddress = u.EmailAddress,
                                Name = u.Name,
                                ProfileImage = u.ProfileImage,
                            }).FirstOrDefault(),
                            UserLiked = userId != null ? a.User_Comment_Likes.Any(ucl => ucl.UserId == userId) : false,
                            UserDisLiked = userId != null ? a.User_Comment_DisLikes.Any(ucd => ucd.UserId == userId) : false,
                             
                        }).ToList();
                 
                return data;
            }
        }


        public IResult InsertComment(Comment comment)
        {
            using (var context = new DBContextBase())
            {
                try
                {
                    var addedEntity = context.Entry(comment);
                    addedEntity.State = EntityState.Added;

                    Article relatedArticle = context.Articles.FirstOrDefault(a => a.Id == comment.ArticleId);
                     
                    relatedArticle.CountComment += 1;
                    context.SaveChanges();
                    return new ResultSuccess("Yorum başarıyla kaydedildi");
                }
                catch (Exception)
                {

                    return new ResultError("Yorum kaydedilemedi");
                } 

            }
        }

        public IResult DeleteComment(int commentId)
        {
            using (var context = new DBContextBase())
            {
                try
                {
                    var deletedComment = context.Set<Comment>().Where(c => c.Id == commentId).SingleOrDefault();
                    Article relatedArticle = context.Articles.FirstOrDefault(a => a.Id == deletedComment.ArticleId);

                    context.Remove(deletedComment);
                    relatedArticle.CountComment -= 1;
                    context.SaveChanges();
                    return new ResultSuccess("Silindi");

                }
                catch (Exception)
                {

                    return new ResultError("Silme işlemi gerçekleştirilemedi");
                }
            }
        }





        public IDataResult<int> LikeCommentProcess(CommentLikeDislikeRequest commentLikeDislikeRequest)
        {
            using (var context = new DBContextBase())
            {

                Comment relatedComment = context.Comments.FirstOrDefault(c => c.Id == commentLikeDislikeRequest.CommentId);

                bool userLikedBefore = context.User_Comment_Likes.Any(ucl => ucl.UserId == commentLikeDislikeRequest.UserId && ucl.CommentId == commentLikeDislikeRequest.CommentId);


                if (userLikedBefore)
                {
                    var relation = context.Set<User_Comment_Like>().Where(ucl => ucl.CommentId == commentLikeDislikeRequest.CommentId && ucl.UserId == commentLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedComment.CountLike -= 1;
                        context.SaveChanges();
                        return new DataResultSuccess<int>(2, "Beğeni geri alındı");
                    }
                    return new DataResultError<int>("İşlem gerçekleştirilemedi");
                }
                bool userDislikedBefore = context.User_Comment_DisLikes.Any(ucd => ucd.UserId == commentLikeDislikeRequest.UserId && ucd.CommentId == commentLikeDislikeRequest.CommentId);

                if (userDislikedBefore)
                {
                    var relation = context.Set<User_Comment_DisLike>().Where(ucd => ucd.CommentId == commentLikeDislikeRequest.CommentId && ucd.UserId == commentLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedComment.CountDisLike -= 1;
                    }
                }



                var newRelation = new User_Comment_Like
                {
                    CommentId = commentLikeDislikeRequest.CommentId,
                    UserId = commentLikeDislikeRequest.UserId
                };

                context.User_Comment_Likes.Add(newRelation);
                relatedComment.CountLike += 1;
                context.SaveChanges();

                return new DataResultSuccess<int>(1, "Beğeni işlemi başarılı");
            }
        }
        public IDataResult<int> DislikeCommentProcess(CommentLikeDislikeRequest commentLikeDislikeRequest)
        {
            using (var context = new DBContextBase())
            {

                Comment relatedComment = context.Comments.FirstOrDefault(c => c.Id == commentLikeDislikeRequest.CommentId);

                bool userDislikedBefore = context.User_Comment_DisLikes.Any(ucd => ucd.UserId == commentLikeDislikeRequest.UserId && ucd.CommentId == commentLikeDislikeRequest.CommentId);


                if (userDislikedBefore)
                {
                    var relation = context.Set<User_Comment_DisLike>().Where(ucd => ucd.CommentId == commentLikeDislikeRequest.CommentId && ucd.UserId == commentLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedComment.CountDisLike -= 1;
                        context.SaveChanges();
                        return new DataResultSuccess<int>(2, "Dislike geri alındı");
                    }
                    return new DataResultError<int>("İşlem gerçekleştirilemedi");
                }
                bool userLikedBefore = context.User_Comment_Likes.Any(ucl => ucl.UserId == commentLikeDislikeRequest.UserId && ucl.CommentId == commentLikeDislikeRequest.CommentId);

                if (userLikedBefore)
                {
                    var relation = context.Set<User_Comment_Like>().Where(ucl => ucl.CommentId == commentLikeDislikeRequest.CommentId && ucl.UserId == commentLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedComment.CountLike -= 1;
                    }
                }



                var newRelation = new User_Comment_DisLike
                {
                    CommentId = commentLikeDislikeRequest.CommentId,
                    UserId = commentLikeDislikeRequest.UserId
                };

                context.User_Comment_DisLikes.Add(newRelation);
                relatedComment.CountDisLike += 1;
                context.SaveChanges();

                return new DataResultSuccess<int>(1, "İşlem başarılı");
            }
        }

    }
}
