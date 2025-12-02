using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.OperationClaim;
using Core.RequestResponseDto.User;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EFCore
{
    public class EfUserDal : EfRepositoryBase<User, DBContextBase>, IUserDal
    {

        public void UpdateUser(UserUpdateRequest userUpdateRequest)
        {
            using (var context = new DBContextBase())
            {
                var updatedEntity = context.Users.Where(u=>u.Id == userUpdateRequest.Id).FirstOrDefault();
                if(updatedEntity != null)
                {
                    updatedEntity.Name = userUpdateRequest.Name != null ? userUpdateRequest.Name : updatedEntity.Name;
                    updatedEntity.ProfileImage = userUpdateRequest.ProfileImage != null ? userUpdateRequest.ProfileImage : updatedEntity.ProfileImage; 
                    context.SaveChanges();
                }
            }
        }


        public void UpdateForPassword(UserPasswordUpdate userPasswordUpdate)
        {
            using (var context = new DBContextBase())
            {
                var updatedEntity = context.Users.Where(u => u.Id == userPasswordUpdate.UserId).FirstOrDefault();
                if (updatedEntity != null && userPasswordUpdate.PasswordSalt != null && userPasswordUpdate.PasswordHash != null)
                {
                    updatedEntity.PasswordHash =  userPasswordUpdate.PasswordHash;
                    updatedEntity.PasswordSalt =   userPasswordUpdate.PasswordSalt;
                    context.SaveChanges();
                }
            }
        }


        public List<OperationClaim> GetOperationClaims(int userId)
        {
            using (var context = new DBContextBase())
            {
                var result = from operationClaim in context.OperationClaims
                             join userOperationClaim in context.UserOperationClaims
                                 on operationClaim.Id equals userOperationClaim.OperationClaimId
                             where userOperationClaim.UserId == userId
                             select new OperationClaim { Id = operationClaim.Id, Name = operationClaim.Name };

                return result.ToList();
            }
        }



        public List<Article> GetFavorArticles(int userId)
        {
            using (var context = new DBContextBase())
            {
                //var user_value = context.Users.Include(u => u.Favories).ThenInclude(f => f.Article).FirstOrDefault(u => u.Id == userId);

                //if (user_value != null)
                //{ 
                //    var articles = user_value.Favories.Select(f => f.Article).ToList(); 
                //    return articles;
                //}
                //return new List<Article>();

                //var result = from articles in context.Articles
                //             join favories in context.Favories
                //                 on articles.Id equals favories.ArticleId
                //             where favories.UserId == userId
                //             select new Article { Id = articles.Id, Description = articles.Description, AddedDate = articles.AddedDate, Title = articles.Title };
                //return result.ToList();

                return context.Set<User_Favorie_Article>().Where(ufa => ufa.UserId == userId).Select(ufa => ufa.Article).ToList(); ;
            }
        }
        public void AddFavoriArticle(User_ArticleRequest favoriArticleRequest)
        {
            using (var context = new DBContextBase())
            {
                var newFavorites = new User_Favorie_Article
                {
                    UserId = favoriArticleRequest.UserId,
                    ArticleId = favoriArticleRequest.ArticleId
                };

                context.User_Favorie_Articles.Add(newFavorites);
                context.SaveChanges();
            }
        }

        public void DeleteFavoriArticle(User_ArticleRequest favoriArticleRequest)
        {
            using (var context = new DBContextBase())
            {
                var userFavArticle = context.Set<User_Favorie_Article>().Where(ufa => ufa.UserId == favoriArticleRequest.UserId && ufa.ArticleId == favoriArticleRequest.ArticleId).SingleOrDefault();
                context.Remove(userFavArticle);
                context.SaveChanges();
            }
        }

    }
}
