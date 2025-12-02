using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Biography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BiographyController : ControllerBase
    {
        private readonly IBiographyService _biographyService;
        private readonly IMapper _mapper;

        public BiographyController(IBiographyService biographyService, IMapper mapper)
        {
            _biographyService = biographyService;
            _mapper = mapper;
        }


        [HttpGet("get")]
        public IActionResult Index()
        {
            var result = _biographyService.Get();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

         

        [HttpPost("add")]
        public IActionResult Add(BiographyRequestDto biographyRequestDto)
        {
            var result = _biographyService.Add(_mapper.Map<Biography>(biographyRequestDto));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpPut("update")]
        public IActionResult Update(Biography biography)
        {
            var result = _biographyService.Update(biography);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
    }
}
