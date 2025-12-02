using Core.DataAccess;
using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IArticleDal:IRepository<Article>
    {
        List<ArticleResponseIntroViewModel> GetAllByParams(int? userId, int? pagination = 1, int? categoryId = null, int? sortId = 1);


        IDataResult<int> LikeArticleProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest);
        IDataResult<int> DislikeArticleProcess(ArticleLikeDislikeRequest articleLikeDislikeRequest);

        void AddTag(ArticleTagRequest articleTagRequest);
        void DeleteTag(ArticleTagRequest articleTagRequest);
        
        void AddCategory(ArticleCateogoryRequest articleCateogoryRequest);
        void DeleteCategory(ArticleCateogoryRequest articleCateogoryRequest);


        ArticleResponseDetail GetDetailById(int id);
        ArticleResponseDetail GetDetailByUser(int id, int userId);
        void CreateNewArticle(ArticleRequest articleRequest);
    }
}
