using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Abstract
{
    public interface IArticleService
    {
        IDataResult<List<ArticleResponseIntroViewModel>> GetAllByParams(int? userId, int? pagination = 1, int ? categoryId = null, int? sortId = 1); //, int perPage = 10

        IDataResult<int> LikeProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest);
        IDataResult<int> DisLikeProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest);

        IResult AddTag(ArticleTagRequest articleTagRequest);
        IResult DeleteTag(ArticleTagRequest articleTagRequest);


        IResult AddCategory(ArticleCateogoryRequest articleCateogoryRequest);
        IResult DeleteCategory(ArticleCateogoryRequest articleCateogoryRequest);


        IDataResult<Article> GetById(int id);
        IDataResult<ArticleResponseDetail> GetDetailByUser(int id, int userId);
        IDataResult<ArticleResponseDetail> GetDetailById(int id);
        IResult Add(ArticleRequest articleRequest);
        IResult Delete(int id);
        IResult Update(Article article);
    }
}
