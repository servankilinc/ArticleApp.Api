using Core.DataAccess;
using Core.Entity;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.RequestResponseDto.Article;
using Core.Utilities.Result;
using Core.RequestResponseDto.Tag;
using Core.RequestResponseDto.Category;

namespace DataAccess.Concrete.EFCore
{
    public class EfArticleDal : EfRepositoryBase<Article, DBContextBase>, IArticleDal
    {





        public List<ArticleResponseIntroViewModel> GetAllByParams(int? userId, int? pagination = 1, int? categoryId = null, int? sortId = 1)
        {
            using (var context = new DBContextBase())
            {

                if (pagination == null || pagination <= 0)
                {
                    pagination = 1;
                }

                int valueForPagination = Convert.ToInt32(pagination) - 1;
                int quantityItemPerPAge = 10;


                List<ArticleResponseIntroViewModel> data; 

                switch (sortId)
                {
                    case 1:  
                        data = context.Articles.Where(filter => categoryId == null || filter.Article_Categories.Any(Article_Category => Article_Category.CategoryId == categoryId))
                            .Select(a => 
                                new ArticleResponseIntroViewModel() { 
                                    Article = new ArticleResponseIntrouduce()
                                    {
                                        Id=a.Id,
                                        Title =a.Title,
                                        BannerImage =a.BannerImage,
                                        Date=a.Date,
                                        CountFavorite=a.CountFavorite,
                                        CountLike=a.CountLike,
                                        CountDisLike=a.CountDisLike,
                                        CountComment=a.CountComment 
                                    }, 
                                    UserAddedFav = userId !=null ? a.User_Favorie_Articles.Any(uaf=> uaf.UserId == userId) : false,
                                    UserLiked = userId != null ? a.User_Article_Likes.Any(ual => ual.UserId == userId) : false,
                                    UserDisLiked = userId != null ? a.User_Article_DisLikes.Any(uad => uad.UserId == userId) : false, 
                                })
                                .Skip(valueForPagination * quantityItemPerPAge).Take(quantityItemPerPAge).OrderByDescending(A => A.Article.Date).ToList();
                        break;

                    case 2:  
                        data = context.Articles.Where(filter => categoryId == null || filter.Article_Categories.Any(Article_Category => Article_Category.CategoryId == categoryId))
                            .Select(a =>
                                new ArticleResponseIntroViewModel()
                                {
                                    Article = new ArticleResponseIntrouduce()
                                    {
                                        Id = a.Id,
                                        Title = a.Title,
                                        BannerImage = a.BannerImage,
                                        Date = a.Date,
                                        CountFavorite = a.CountFavorite,
                                        CountLike = a.CountLike,
                                        CountDisLike = a.CountDisLike,
                                        CountComment = a.CountComment
                                    },
                                    UserAddedFav = userId != null ? a.User_Favorie_Articles.Any(uaf => uaf.UserId == userId) : false,
                                    UserLiked = userId != null ? a.User_Article_Likes.Any(ual => ual.UserId == userId) : false,
                                    UserDisLiked = userId != null ? a.User_Article_DisLikes.Any(uad => uad.UserId == userId) : false,
                                })
                                .Skip(valueForPagination * quantityItemPerPAge).Take(quantityItemPerPAge).OrderBy(A => A.Article.Date).ToList();
                        break;

                    // 3 ve 4 okunma sayışarına göre sıralanacak entity revize edilmeli
                    case 5:
                        data = context.Articles.Where(filter => categoryId == null || filter.Article_Categories.Any(Article_Category => Article_Category.CategoryId == categoryId))
                            .Select(a =>
                                new ArticleResponseIntroViewModel()
                                {
                                    Article = new ArticleResponseIntrouduce()
                                    {
                                        Id = a.Id,
                                        Title = a.Title,
                                        BannerImage = a.BannerImage,
                                        Date = a.Date,
                                        CountFavorite = a.CountFavorite,
                                        CountLike = a.CountLike,
                                        CountDisLike = a.CountDisLike,
                                        CountComment = a.CountComment
                                    },
                                    UserAddedFav = userId != null ? a.User_Favorie_Articles.Any(uaf => uaf.UserId == userId) : false,
                                    UserLiked = userId != null ? a.User_Article_Likes.Any(ual => ual.UserId == userId) : false,
                                    UserDisLiked = userId != null ? a.User_Article_DisLikes.Any(uad => uad.UserId == userId) : false,
                                })
                                .Skip(valueForPagination * quantityItemPerPAge).Take(quantityItemPerPAge).OrderByDescending(A => A.Article.CountLike).ToList();
                        break;

                    case 6:
                        data = context.Articles.Where(filter => categoryId == null || filter.Article_Categories.Any(Article_Category => Article_Category.CategoryId == categoryId))
                            .Select(a =>
                                new ArticleResponseIntroViewModel()
                                {
                                    Article = new ArticleResponseIntrouduce()
                                    {
                                        Id = a.Id,
                                        Title = a.Title,
                                        BannerImage = a.BannerImage,
                                        Date = a.Date,
                                        CountFavorite = a.CountFavorite,
                                        CountLike = a.CountLike,
                                        CountDisLike = a.CountDisLike,
                                        CountComment = a.CountComment
                                    },
                                    UserAddedFav = userId != null ? a.User_Favorie_Articles.Any(uaf => uaf.UserId == userId) : false,
                                    UserLiked = userId != null ? a.User_Article_Likes.Any(ual => ual.UserId == userId) : false,
                                    UserDisLiked = userId != null ? a.User_Article_DisLikes.Any(uad => uad.UserId == userId) : false,
                                })
                                .Skip(valueForPagination * quantityItemPerPAge).Take(quantityItemPerPAge).OrderByDescending(A => A.Article.CountDisLike).ToList();
                        break;

                    case 7: 
                        data = context.Articles.Where(filter => categoryId == null || filter.Article_Categories.Any(Article_Category => Article_Category.CategoryId == categoryId))
                            .Select(a =>
                                new ArticleResponseIntroViewModel()
                                {
                                    Article = new ArticleResponseIntrouduce()
                                    {
                                        Id = a.Id,
                                        Title = a.Title,
                                        BannerImage = a.BannerImage,
                                        Date = a.Date,
                                        CountFavorite = a.CountFavorite,
                                        CountLike = a.CountLike,
                                        CountDisLike = a.CountDisLike,
                                        CountComment = a.CountComment
                                    },
                                    UserAddedFav = userId != null ? a.User_Favorie_Articles.Any(uaf => uaf.UserId == userId) : false,
                                    UserLiked = userId != null ? a.User_Article_Likes.Any(ual => ual.UserId == userId) : false,
                                    UserDisLiked = userId != null ? a.User_Article_DisLikes.Any(uad => uad.UserId == userId) : false,
                                })
                                .Skip(valueForPagination * quantityItemPerPAge).Take(quantityItemPerPAge).OrderByDescending(A => A.Article.CountComment).ToList();
                        break;

                    default: 
                        data = context.Articles.Where(filter => categoryId == null || filter.Article_Categories.Any(Article_Category => Article_Category.CategoryId == categoryId))
                            .Select(a =>
                                new ArticleResponseIntroViewModel()
                                {
                                    Article = new ArticleResponseIntrouduce()
                                    {
                                        Id = a.Id,
                                        Title = a.Title,
                                        BannerImage = a.BannerImage,
                                        Date = a.Date,
                                        CountFavorite = a.CountFavorite,
                                        CountLike = a.CountLike,
                                        CountDisLike = a.CountDisLike,
                                        CountComment = a.CountComment
                                    },
                                    UserAddedFav = userId != null ? a.User_Favorie_Articles.Any(uaf => uaf.UserId == userId) : false,
                                    UserLiked = userId != null ? a.User_Article_Likes.Any(ual => ual.UserId == userId) : false,
                                    UserDisLiked = userId != null ? a.User_Article_DisLikes.Any(uad => uad.UserId == userId) : false,
                                })
                                .Skip(valueForPagination * quantityItemPerPAge).Take(quantityItemPerPAge).OrderByDescending(A => A.Article.Date).ToList();
                        break;
                }

                 
                return data;
            }
        }



        public IDataResult<int> LikeArticleProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest)
        {
            using (var context = new DBContextBase())
            {

                // ARTICLE LIKE DISLIKE COUNTS SHOULD BE CAHNGE
                Article relatedArticle = context.Articles.FirstOrDefault(a => a.Id == articleLikeDislikeRequest.ArticleId); 

                
                bool userLikedBefore = context.User_Article_Likes.Any(ual => ual.UserId == articleLikeDislikeRequest.UserId && ual.ArticleId == articleLikeDislikeRequest.ArticleId);
                

                // THIS FIELD PROVIDE TO REMOVE LIKE FROM RELATED USER
                if(userLikedBefore)
                { 
                        var relation = context.Set<User_Article_Like>().Where(ual => ual.ArticleId == articleLikeDislikeRequest.ArticleId && ual.UserId == articleLikeDislikeRequest.UserId).SingleOrDefault();
                        if(relation != null)
                        {

                            context.Remove(relation);
                            relatedArticle.CountLike -=1;
                            context.SaveChanges();
                            return new DataResultSuccess<int>(2,"Beğeni geri alındı");
                        }
                        return new DataResultError<int>("İşlem gerçekleştirilemedi");
                }

                // HANDLE USER DISLIKED BEFORE SAME ARTICLE WE SHOULD TO REMOVE OLD DISLIKE PROCESS in FOLOWING FIELD
                bool userDisLikedBefore = context.User_Article_DisLikes.Any(uad => uad.UserId == articleLikeDislikeRequest.UserId && uad.ArticleId == articleLikeDislikeRequest.ArticleId);

                if (userDisLikedBefore)
                {
                    var relation = context.Set<User_Article_DisLike>().Where(uad => uad.ArticleId == articleLikeDislikeRequest.ArticleId && uad.UserId == articleLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedArticle.CountDisLike -= 1; 
                    } 
                }



                var newRelation = new User_Article_Like
                {
                    ArticleId = articleLikeDislikeRequest.ArticleId,
                    UserId = articleLikeDislikeRequest.UserId
                };

                context.User_Article_Likes.Add(newRelation);
                relatedArticle.CountLike += 1; 
                context.SaveChanges();

                return new DataResultSuccess<int>(1,"Beğeni işlemi başarılı"); 
            }
        }

        public IDataResult<int> DislikeArticleProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest)
        {
            using (var context = new DBContextBase())
            {
                // ARTICLE LIKE DISLIKE COUNTS SHOULD BE CAHNGE
                Article relatedArticle = context.Articles.FirstOrDefault(a => a.Id == articleLikeDislikeRequest.ArticleId);


                bool userDisLikedBefore = context.User_Article_DisLikes.Any(uad => uad.UserId == articleLikeDislikeRequest.UserId && uad.ArticleId == articleLikeDislikeRequest.ArticleId);
                 
                // THIS FIELD PROVIDE TO REMOVE DISLIKE FROM RELATED USER
                if (userDisLikedBefore)
                {
                    var relation = context.Set<User_Article_DisLike>().Where(uad => uad.ArticleId == articleLikeDislikeRequest.ArticleId && uad.UserId == articleLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedArticle.CountDisLike -= 1;
                        context.SaveChanges();

                        return new DataResultSuccess<int>(2,"Dislike geri alındı");
                    }
                    return new DataResultError<int>("İşlem gerçekleştirilemedi");
                }

                // HANDLE USER LIKED BEFORE SAME ARTICLE WE SHOULD TO REMOVE OLD LIKE PROCESS in FOLOWING FIELD
                bool userLikedBefore = context.User_Article_Likes.Any(ual => ual.UserId == articleLikeDislikeRequest.UserId && ual.ArticleId == articleLikeDislikeRequest.ArticleId);

                if (userLikedBefore)
                {
                    var relation = context.Set<User_Article_Like>().Where(ual => ual.ArticleId == articleLikeDislikeRequest.ArticleId && ual.UserId == articleLikeDislikeRequest.UserId).SingleOrDefault();
                    if (relation != null)
                    {
                        context.Remove(relation);
                        relatedArticle.CountLike -= 1;
                    }
                }

                var newRelation = new User_Article_DisLike
                {
                    ArticleId = articleLikeDislikeRequest.ArticleId,
                    UserId = articleLikeDislikeRequest.UserId
                };

                context.User_Article_DisLikes.Add(newRelation);
                relatedArticle.CountDisLike += 1;
                context.SaveChanges();

                return new DataResultSuccess<int>(1, "İşlem başarılı");
            }
        }


        public ArticleResponseDetail GetDetailById(int id)
        {
            using (var context = new DBContextBase())
            {
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                var article = context.Articles.Where(a => a.Id == id).Include(x => x.User_Article_Likes).FirstOrDefault();

                var categories = context.Set<Article_Category>().Where(ac => ac.ArticleId == id).Select(ac => new CategoryResponse() { Id = ac.Category.Id, Name = ac.Category.Name }).ToList();
                var tags = context.Set<Article_Tag>().Where(ac => ac.ArticleId == id).Select(ac => new TagResponse() { Id = ac.Tag.Id, Content = ac.Tag.Content }).ToList();
                 

                var test = new ArticleResponseDetail()
                {
                    Id = article.Id,
                    Date = article.Date,
                    BannerImage = article.BannerImage,
                    Title = article.Title,
                    Content = article.Content,
                    CountComment = article.CountComment,
                    CountLike = article.CountLike,
                    CountDisLike = article.CountDisLike,
                    CountFavorite = article.CountFavorite,
                    Categories = categories,
                    Tags = tags,
                };

                return test;
            }
        }

        public ArticleResponseDetail GetDetailByUser(int id, int userId)
        {
            using(var context = new DBContextBase()) 
            {
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                var article = context.Articles.Where(a => a.Id == id).Include(x=>x.User_Article_Likes).FirstOrDefault();

                var categories = context.Set<Article_Category>().Where(ac => ac.ArticleId == id).Select(ac => new CategoryResponse() { Id = ac.Category.Id, Name= ac.Category.Name }).ToList();
                var tags = context.Set<Article_Tag>().Where(ac => ac.ArticleId == id).Select(ac => new TagResponse() { Id = ac.Tag.Id , Content=ac.Tag.Content }).ToList();

                bool userLikedBefore = context.Articles.Where(a => a.Id == id).Select(x => x.User_Article_Likes.Any(ual=>ual.UserId==userId)).FirstOrDefault();
                //context.User_Article_Likes.Any(ual => ual.UserId == userId && ual.ArticleId == id);
                bool userDisLikedBefore = context.Articles.Where(a => a.Id == id).Select(x => x.User_Article_DisLikes.Any(uad => uad.UserId == userId)).FirstOrDefault();
                //context.User_Article_DisLikes.Any(uad => uad.UserId == userId && uad.ArticleId == id);

                var test = new ArticleResponseDetail()
                {
                    Id = article.Id,
                    Date = article.Date,
                    BannerImage = article.BannerImage,
                    Title = article.Title,
                    Content = article.Content,
                    CountComment = article.CountComment,
                    CountLike = article.CountLike,
                    CountDisLike = article.CountDisLike,
                    CountFavorite = article.CountFavorite, 
                    Categories = categories,
                    Tags = tags, 
                    userLiked = userLikedBefore,
                    userDisLiked = userDisLikedBefore
                };

                return test;
            }
        }


        public void CreateNewArticle(ArticleRequest articleRequest)
        {
            using (var context = new DBContextBase())
            {
                var _article = new Article()
                {
                    Content = articleRequest.Content,
                    Title = articleRequest.Title,
                    _UserId = articleRequest.UserId,
                    BannerImage = articleRequest.BannerImage
                };


                // CATEGORY-ARTİCLE REALATION
                var _categories = new List<Article_Category>();
                foreach (int item in articleRequest.Categories)
                {
                    Category currentCategory = context.Categories.Where(c => c.Id == item).FirstOrDefault();
                    if(currentCategory != null)
                    {
                        _categories.Add(new Article_Category()
                        {
                            Article = _article,
                            Category = currentCategory,
                        });
                    }
                }

                // TAG-ARTİCLE REALATION
                var _tags= new List<Article_Tag>();
                foreach (int item in articleRequest.Tags)
                {
                    Tag currentTag = context.Tags.Where(t=> t.Id == item).FirstOrDefault();
                    if (currentTag != null)
                    {
                        _tags.Add(new Article_Tag()
                        {
                            Article = _article,
                            Tag = currentTag,
                        });
                    }
                } 

                _article.Article_Categories = _categories;
                _article.Article_Tags = _tags;

                context.Articles.Add(_article);
                context.SaveChanges();
                
            } 
        }


         


        public void AddTag(ArticleTagRequest articleTagRequest)
        {
            using (var context = new DBContextBase())
            {
                var newRelation = new Article_Tag
                { 
                    ArticleId = articleTagRequest.ArticleId,
                    TagId = articleTagRequest.TagId 
                };

                context.Article_Tags.Add(newRelation);
                context.SaveChanges();
            }
        }

        public void DeleteTag(ArticleTagRequest articleTagRequest)
        {
            using (var context = new DBContextBase())
            {
                var relation = context.Set<Article_Tag>().Where(at => at.ArticleId == articleTagRequest.ArticleId && at.TagId == articleTagRequest.TagId).SingleOrDefault();
                context.Remove(relation);
                context.SaveChanges();
            }
        }


        public void AddCategory(ArticleCateogoryRequest articleCateogoryRequest)
        {
            using (var context = new DBContextBase())
            {
                var newRelation = new Article_Category
                {
                    ArticleId = articleCateogoryRequest.ArticleId,
                    CategoryId = articleCateogoryRequest.CategoryId
                };

                context.Article_Categories.Add(newRelation);
                context.SaveChanges();
            }
        }

        public void DeleteCategory(ArticleCateogoryRequest articleCateogoryRequest)
        {
            using (var context = new DBContextBase())
            {
                var relation = context.Set<Article_Category>().Where(ac => ac.ArticleId == articleCateogoryRequest.ArticleId && ac.CategoryId == articleCateogoryRequest.CategoryId).SingleOrDefault();
                context.Remove(relation);
                context.SaveChanges();
            }
        }

    }
}
