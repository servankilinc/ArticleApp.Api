using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Carousel
{
    public class CarouselHomeRequest
    {
        [Required]
        public string? Source { get; set; }
    }
}
