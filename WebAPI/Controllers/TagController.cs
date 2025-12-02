using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Tag;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tagService;
        private readonly IMapper _mapper;

        public TagController(ITagService tagService, IMapper mapper)
        {
            _tagService = tagService;
            _mapper = mapper;
        }


        [HttpGet("get")]
        public IActionResult Index(int id)
        {
            var result = _tagService.GetById(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(_mapper.Map<TagResponse>(result.Data));
        }


        [HttpGet("getAll")]
        public IActionResult GetAll()
        {
            var result = _tagService.GetAll();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(_mapper.Map<List<TagResponse>>(result.Data));
        }

        [HttpPost("add")]
        public IActionResult Add(TagRequset tagRequset)
        {

            var result = _tagService.Add(_mapper.Map<Tag>(tagRequset));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpPut("update")]
        public IActionResult Update(TagRequsetUpdate tagRequsetUpdate)
        {
            var result = _tagService.Update(_mapper.Map<Tag>(tagRequsetUpdate));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result = _tagService.Delete(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
    }
}
