using AutoMapper;
using Bussines.Abstract;
using Bussines.Auth;
using Core.Entity;
using Core.RequestResponseDto;
using Core.RequestResponseDto.User;
using Core.Utilities.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UserController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }



        [HttpGet("get")]
        public IActionResult Index(int id)
        {
            var result_user = _userService.GetById(id);

            if (!result_user.Success)
            {
                return BadRequest(result_user.Message);
            }

            return Ok(_mapper.Map<UserResponseIntro>(result_user.Data) );
        }




        [HttpGet("getAll")] 
        public IActionResult getAll()
        {
            var result_users = _userService.GetAll();

            if (!result_users.Success)
            {
                return BadRequest(result_users.Message);
            }

            return Ok( _mapper.Map<List<UserResponseIntro>>(result_users.Data) );
        }



        [HttpPut("update")]
        public IActionResult Update(UserUpdateRequest UserUpdateRequest)
        { 
            var result_update = _userService.Update(UserUpdateRequest);

            if (!result_update.Success)
            {
                return BadRequest(result_update.Message);
            }

            return Ok(result_update.Message);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result_delete = _userService.Delete(id);

            if (!result_delete.Success)
            {
                return BadRequest(result_delete.Message);
            }

            return Ok(result_delete.Message);
        }


        [HttpPost("getAllFavoriArticles")]
        public IActionResult GetAllFavoriArticles(int userId)
        { 
            var result_getAllArticles = _userService.GetFavorArticles(userId);

            if (!result_getAllArticles.Success)
            {
                return BadRequest(result_getAllArticles.Message);
            }

            return Ok(result_getAllArticles.Data);
        }


        [HttpPost("addFavoriArticle")]
        public IActionResult AddFavoriArticle(User_ArticleRequest addFavoriArticleRequest)
        {
            var result_addArticle = _userService.AddFavArticle(addFavoriArticleRequest);

            if (!result_addArticle.Success)
            {
                return BadRequest(result_addArticle.Message);
            }

            return Ok(result_addArticle.Message);
        }



        [HttpPost("deleteFavoriArticle")]
        public IActionResult AddFavoriarticle(User_ArticleRequest addFavoriArticleRequest)
        {
            var result_addArticle = _userService.DeleteFavArticle(addFavoriArticleRequest);

            if (!result_addArticle.Success)
            {
                return BadRequest(result_addArticle.Message);
            }

            return Ok(result_addArticle.Message);
        }

    }
}
