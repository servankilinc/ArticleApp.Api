using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.FooterLink;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FooterLinkController : ControllerBase
    {
        private readonly IFooterLinkService _footerLinkService;
        private readonly IMapper _mapper;

        public FooterLinkController(IFooterLinkService footerLinkService, IMapper mapper) 
        {
            _footerLinkService = footerLinkService;
            _mapper = mapper;
        }


        [HttpGet("get")]
        public IActionResult Index(int id)
        {
            var result = _footerLinkService.GetById(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }


        [HttpGet("getAll")]
        public IActionResult GetAll()
        {
            var result = _footerLinkService.GetAll();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }


        [HttpPost("add")]
        public IActionResult Add(FooterLinkRequestDto footerLinkReqDto)
        {
            var result = _footerLinkService.Add(_mapper.Map<FooterLink>(footerLinkReqDto));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpPut("update")]
        public IActionResult Update(FooterLink footerLink)
        {
            var result = _footerLinkService.Update(footerLink);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result = _footerLinkService.Delete(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
    }
}
