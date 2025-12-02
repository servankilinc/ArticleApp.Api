using AutoMapper;
using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto.Carousel;
using Core.RequestResponseDto.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarouselHomeController : ControllerBase
    {
        private readonly ICarouselHomeService _carouselHomeService;
        private readonly IMapper _mapper;

        public CarouselHomeController(ICarouselHomeService carouselHomeService, IMapper mapper)
        {
            _carouselHomeService = carouselHomeService;
            _mapper = mapper; 
        }


        [HttpGet("get")]
        public IActionResult Index(int id)
        {
            var result = _carouselHomeService.GetById(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }


        [HttpGet("getAll")]
        public IActionResult GetAll()
        {
            var result = _carouselHomeService.GetAll();

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpPost("add")]
        public IActionResult Add(CarouselHomeRequest carouselHomeRequest)
        {
            var result = _carouselHomeService.Add(_mapper.Map<CarouselHome>(carouselHomeRequest));

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpPut("update")]
        public IActionResult Update(CarouselHome carouselHome)
        {
            var result = _carouselHomeService.Update(carouselHome);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var result = _carouselHomeService.Delete(id);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

    }
}
