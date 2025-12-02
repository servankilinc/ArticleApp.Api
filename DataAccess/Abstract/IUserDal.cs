using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IUserDal:IRepository<User>
    {
        List<OperationClaim> GetOperationClaims(int userId); 


        List<Article> GetFavorArticles(int userId);
        void AddFavoriArticle(User_ArticleRequest favoriArticleRequest);
        void DeleteFavoriArticle(User_ArticleRequest favoriArticleRequest);

        void UpdateUser(UserUpdateRequest userUpdateRequest);
        void UpdateForPassword(UserPasswordUpdate userPasswordUpdate);
    }
}
