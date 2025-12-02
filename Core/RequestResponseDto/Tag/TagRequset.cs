using Core.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Tag
{
    public class TagRequset
    { 
        [Required]
        public string? Content { get; set; }
    }
}
