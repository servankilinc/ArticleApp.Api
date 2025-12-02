using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Sorts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SortingListsController : ControllerBase
    {
        private readonly ISortListArticleService _sortListArticleService;
        private readonly ISortListFavUserArticleService _sortListFavUserArticleService;
        private readonly IMapper _mapper;

        public SortingListsController(ISortListArticleService sortListArticleService, ISortListFavUserArticleService sortListFavUserArticleService, IMapper mapper)
        {
            _sortListArticleService = sortListArticleService;
            _sortListFavUserArticleService = sortListFavUserArticleService;
            _mapper = mapper;
        }



        [HttpGet("getSortItemForArticle")]
        public IActionResult GetSortItemForArticle(int id)
        {
            var result = _sortListArticleService.GetById(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }
        
        [HttpGet("getArticleSortItemForUserFav")]
        public IActionResult GetArticleSortItemForUserFav(int id)
        {
            var result = _sortListFavUserArticleService.GetById(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }


        [HttpGet("getAllSortItmesForArticle")]
        public IActionResult GetAllSortItmesForArticle()
        {
            var result = _sortListArticleService.GetAll();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }
        [HttpGet("getAllSortItmesForArticleUserFav")]
        public IActionResult GetAllSortItmesForArticleUserFav()
        {
            var result = _sortListFavUserArticleService.GetAll();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpPost("addSortItemForArticle")]
        public IActionResult AddSortItemForArticle(SortRequestDto sortRequestDto)
        {
            var result = _sortListArticleService.Add(_mapper.Map<SortListArticle>(sortRequestDto));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
        [HttpPost("addSortItemForArticleUserFav")]
        public IActionResult AddSortItemForArticleUserFav(SortRequestDto sortRequestDto)
        {
            var result = _sortListFavUserArticleService.Add(_mapper.Map<SortListArticleUserFav>(sortRequestDto));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpPut("updateSortItemForArticle")]
        public IActionResult UpdateSortItemForArticle(SortListArticle sortListArticle)
        {
            var result = _sortListArticleService.Update(sortListArticle);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
        
        [HttpPut("updateSortItemForArticleUserFav")]
        public IActionResult UpdateSortItemForArticleUserFav(SortListArticleUserFav sortListArticleUserFav)
        {
            var result = _sortListFavUserArticleService.Update(sortListArticleUserFav);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("deleteSortItemForArticle")]
        public IActionResult DeleteSortItemForArticle(int id)
        {
            var result = _sortListArticleService.Delete(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("deleteSortItemForArticleUserFav")]
        public IActionResult DeleteSortItemForArticleUserFav(int id)
        {
            var result = _sortListFavUserArticleService.Delete(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

    }
}
