using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.OperationClaim;
using Core.RequestResponseDto.User;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface IUserService
    {
        IDataResult<List<Article>> GetFavorArticles(int userId); 
         
        IResult AddFavArticle(User_ArticleRequest favoriArticleRequest);
        IResult DeleteFavArticle(User_ArticleRequest favoriArticleRequest);

        IDataResult<List<OperationClaim>> GetClaims(int userId);


        IDataResult<List<User>> GetAll();
        IDataResult<User> GetById(int id);
        IDataResult<User> GetByMail(string mail);
        IResult Add(User user);
        IResult Delete(int id);
        IResult Update(UserUpdateRequest user);
        IResult UserPasswordUpdate(UserPasswordUpdate user);

    }
}
