using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Sorts
{
    public class SortRequestDto
    { 
        [Required]
        public string? Text { get; set; }
    }
}
