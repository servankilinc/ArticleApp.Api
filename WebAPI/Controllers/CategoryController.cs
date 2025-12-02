using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Category;
using Core.RequestResponseDto.Tag;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryservice;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryservice, IMapper mapper)
        {
            _categoryservice = categoryservice;
            _mapper = mapper;
        }

        [HttpGet("get")]
        public IActionResult Index(int id)
        {
            var result = _categoryservice.GetById(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(_mapper.Map<CategoryResponse>(result.Data));
        }


        //[Authorize(Roles = "Admin")]
        [HttpGet("getAll")]
        public IActionResult GetAll()
        {
            var result = _categoryservice.GetAll();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpPost("add")]
        public IActionResult Add(CategoryRequest categoryRequest)
        {

            var result = _categoryservice.Add(_mapper.Map<Category>(categoryRequest));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }


        [HttpPut("update")]
        public IActionResult Update(CategoryRequestUpdate categoryRequestUpdate)
        {
            var result = _categoryservice.Update(_mapper.Map<Category>(categoryRequestUpdate));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result = _categoryservice.Delete(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Message);
        }

    }
}
