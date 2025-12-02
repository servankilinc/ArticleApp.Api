using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.OperationClaim;
using Core.RequestResponseDto.User;
using Core.Utilities.Result;
using DataAccess.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Concrete
{
    public class UserManeger : IUserService
    {
        private readonly IUserDal _userDal;

        public UserManeger(IUserDal userDal)
        {
            _userDal = userDal;
        }




        // *********** CLAIM PROCESSES ************** 
        public IDataResult<List<OperationClaim>> GetClaims(int userId)
        {
            try
            {
                var data = _userDal.GetOperationClaims(userId);
                return new DataResultSuccess<List<OperationClaim>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<OperationClaim>>("Getirilemedi");
            }
        } 



        // *********** ARTICLE PROCESSES ************** 
        public IDataResult<List<Article>> GetFavorArticles(int userId)
        {
            try
            {
                var data = _userDal.GetFavorArticles(userId);
                return new DataResultSuccess<List<Article>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<Article>>("Getirilemedi");

            }
        } 
        public IResult AddFavArticle(User_ArticleRequest favoriArticleRequest)
        {
            try
            {
                _userDal.AddFavoriArticle(favoriArticleRequest);
                return new ResultSuccess("Makale başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Makale eklenemedi");
            }
        } 
        public IResult DeleteFavArticle(User_ArticleRequest favoriArticleRequest)
        {
            try
            {
                _userDal.DeleteFavoriArticle(favoriArticleRequest);
                return new ResultSuccess("Makale başarıyla kaldırıldı");
            }
            catch (Exception)
            {
                return new ResultSuccess("Makale kaldırılamadı");
            }
        }




        // *********** CRUD PROCESSES ************** 
        public IResult Add(User user)
        {
            try
            {
                _userDal.Add(user);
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
                _userDal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }

        public IDataResult<List<User>> GetAll()
        {
            try
            {
                var data = _userDal.GetAll();
                return new DataResultSuccess<List<User>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<List<User>>("Getirilemedi");

            }
        }

        public IDataResult<User> GetById(int id)
        {
            try
            {
                var data = _userDal.Get(filter: f => f.Id == id);
                return new DataResultSuccess<User>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<User>("Getirilemedi");

            }
        }

        public IDataResult<User> GetByMail(string mail)
        {
            try
            {
                var data = _userDal.Get(filter: f => f.EmailAddress == mail);
                return new DataResultSuccess<User>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<User>("Getirilemedi");

            }
        }


        public IResult Update(UserUpdateRequest user)
        {
            try
            {
                _userDal.UpdateUser(user);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }

        public IResult UserPasswordUpdate(UserPasswordUpdate userPasswordUpdate)
        {
            try
            {
                _userDal.UpdateForPassword(userPasswordUpdate);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }

    }
}
