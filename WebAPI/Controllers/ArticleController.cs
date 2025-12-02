using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace WebAPI.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ArticleController : ControllerBase
    {
        private readonly IArticleService _articleService;
        private readonly IMapper _mapper;

        public ArticleController(IArticleService articleService, IMapper mapper)
        {
            _articleService = articleService;
            _mapper = mapper;
        }



        [HttpPost("likeArticle")]
        public IActionResult LikeArticle(ArticleLikeDislikeRequest articleLikeDislikeRequest)
        {
            var result_like = _articleService.LikeProcess(articleLikeDislikeRequest);

            if (!result_like.Success)
            {
                return BadRequest(result_like.Message);
            }

            return Ok(result_like);
        }


        [HttpPost("dislikeArticle")]
        public IActionResult DislikeArticle(ArticleLikeDislikeRequest articleLikeDislikeRequest)
        {
            var result_dislike = _articleService.DisLikeProcess(articleLikeDislikeRequest);

            if (!result_dislike.Success)
            {
                return BadRequest(result_dislike.Message);
            }

            return Ok(result_dislike);
        }




        [HttpPost("addTag")]
        public IActionResult AddTag(ArticleTagRequest articleTagRequest)
        {
            var result_addTag = _articleService.AddTag(articleTagRequest);

            if (!result_addTag.Success)
            {
                return BadRequest(result_addTag.Message);
            }

            return Ok(result_addTag);
        }


        [HttpPost("deleteTag")]
        public IActionResult DeleteTag(ArticleTagRequest articleTagRequest)
        {
            var result_deleteTag = _articleService.DeleteTag(articleTagRequest);

            if (!result_deleteTag.Success)
            {
                return BadRequest(result_deleteTag.Message);
            }

            return Ok(result_deleteTag);
        }




        [HttpPost("addCategory")]
        public IActionResult AddCategory(ArticleCateogoryRequest articleCateogoryRequest)
        {
            var result_addCategory = _articleService.AddCategory(articleCateogoryRequest);

            if (!result_addCategory.Success)
            {
                return BadRequest(result_addCategory.Message);
            }

            return Ok(result_addCategory);
        }


        [HttpPost("deleteCategory")]
        public IActionResult DeleteCategory(ArticleCateogoryRequest articleCateogoryRequest)
        {
            var result_deleteCategory = _articleService.DeleteCategory(articleCateogoryRequest);

            if (!result_deleteCategory.Success)
            {
                return BadRequest(result_deleteCategory.Message);
            }

            return Ok(result_deleteCategory);
        }
         




        [HttpGet("GetDetail")]
        public IActionResult GetDetail(int id)
        {
            var result_articles = _articleService.GetDetailById(id);

            if (!result_articles.Success)
            {
                return BadRequest(result_articles.Message);
            }

            return Ok(result_articles);
        }

        [HttpGet("GetDetailByUser")]
        public IActionResult GetDetailByUser(int id, int userId)
        {
            var result_article = _articleService.GetDetailByUser(id, userId);

            if (!result_article.Success)
            {
                return BadRequest(result_article.Message);
            }


            return Ok(result_article);
        }

        [HttpGet("getAll")]
        public IActionResult GetAll(int? userId, int? pag = 1, int? cat= null, int? sort = 1) // , int? pPage = 10
        {
            //int valuePerPage = 10;
            //if(pPage != null || pPage <=0)
            //{
            //    valuePerPage =  Convert.ToInt16(pPage);
            //}

            var result_articles = _articleService.GetAllByParams(userId, pag, cat, sort); // , valuePerPage

            if (!result_articles.Success)
            {
                return BadRequest(result_articles.Message);
            }

            return Ok(result_articles.Data);
        }





        [HttpPost("add")]
        public IActionResult Add(ArticleRequest articleRequest)
        {
            var result_addArticle = _articleService.Add(articleRequest); 

            if (!result_addArticle.Success)
            {
                return BadRequest(result_addArticle.Message);
            }

            return Ok( result_addArticle );
        }



        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result_deleteArticle = _articleService.Delete(id);

            if (!result_deleteArticle.Success)
            {
                return BadRequest(result_deleteArticle.Message);
            }

            return Ok(result_deleteArticle);
        }


        [HttpPut("Update")]
        public IActionResult Update(ArticleRequestUpdate articleRequestUpdate)
        {
            var result_deleteArticle = _articleService.Update(_mapper.Map<Article>(articleRequestUpdate));

            if (!result_deleteArticle.Success)
            {
                return BadRequest(result_deleteArticle.Message);
            }

            return Ok(result_deleteArticle);
        }

    }
}
