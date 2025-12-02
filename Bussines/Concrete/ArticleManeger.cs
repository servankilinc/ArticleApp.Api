using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.OperationClaim;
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
    public class ArticleManeger : IArticleService
    {
        private readonly IArticleDal _articleDal;
        public ArticleManeger(IArticleDal articleDal)
        {
            _articleDal = articleDal; 
        }



        public IDataResult<int> LikeProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest)
        {
            try
            { 
                return _articleDal.LikeArticleProcess(articleLikeDislikeRequest);
                 
            }
            catch (Exception)
            {
                return new DataResultError<int>("İşlem başarısız");
            }
        }

        public IDataResult<int> DisLikeProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest)
        {
            try
            {
                return _articleDal.DislikeArticleProcess(articleLikeDislikeRequest);

            }
            catch (Exception)
            {
                return new DataResultError<int>("İşlem başarısız");
            }
        }




        public IDataResult<List<ArticleResponseIntroViewModel>> GetAllByParams(int? userId, int? pagination = 1, int? categoryId = null, int? sortId = 1) // , int quantityItemPerPAge = 10
        {
            try
            {

                var data = _articleDal.GetAllByParams(userId, pagination, categoryId, sortId);

                return new DataResultSuccess<List<ArticleResponseIntroViewModel>>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            { 
                return new DataResultError<List<ArticleResponseIntroViewModel>>("Getirilemedi"); 
            }
        }


        public IResult AddTag(ArticleTagRequest articleTagRequest)
        {
            try
            {
                _articleDal.AddTag(articleTagRequest); 
                return new ResultSuccess("Etiket başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Etiket eklenemedi");
            }
        }

        public IResult DeleteTag(ArticleTagRequest articleTagRequest)
        {
            try
            {
                _articleDal.DeleteTag(articleTagRequest);
                return new ResultSuccess("Etiket başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Etiket silinemedi");
            }
        }




        public IResult AddCategory(ArticleCateogoryRequest articleCateogoryRequest)
        {
            try
            {
                _articleDal.AddCategory(articleCateogoryRequest);
                return new ResultSuccess("Kategori başarıyla eklendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Kategori eklenemedi");
            }
        }

        public IResult DeleteCategory(ArticleCateogoryRequest articleCateogoryRequest)
        {
            try
            {
                _articleDal.DeleteCategory(articleCateogoryRequest);
                return new ResultSuccess("Kategori başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Kategori silinemedi");
            }
        }



        public IDataResult<Article> GetById(int id)
        {
            try
            {
                var data = _articleDal.Get(filter:f=> f.Id == id);
                return new DataResultSuccess<Article>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<Article>("Getirilemedi");

            }
        }

        public IDataResult<ArticleResponseDetail> GetDetailByUser(int id, int userId)
        {
            try
            {
                var data = _articleDal.GetDetailByUser(id, userId);
                return new DataResultSuccess<ArticleResponseDetail>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<ArticleResponseDetail>("Getirilemedi");

            }
        }
        public IDataResult<ArticleResponseDetail> GetDetailById(int id)
        {
            try
            {
                var data = _articleDal.GetDetailById(id);
                return new DataResultSuccess<ArticleResponseDetail>(data, "Başarıyla getirildi");
            }
            catch (Exception)
            {
                return new DataResultError<ArticleResponseDetail>("Getirilemedi");

            }
        }






        public IResult Add(ArticleRequest articleRequest)
        {
            try
            {
                _articleDal.CreateNewArticle(articleRequest);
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
                _articleDal.Delete(filter: i => i.Id == id);
                return new ResultSuccess("Başarıyla silindi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Silinemedi");
            }
        }



        public IResult Update(Article article)
        {
            try
            {
                _articleDal.Update(article);
                return new ResultSuccess("Başarıyla güncellendi");
            }
            catch (Exception)
            {
                return new ResultSuccess("Güncellenemedi");
            }
        }

    }
}
