using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.FooterLink
{
    public class FooterLinkRequestDto
    { 
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? ContactLink { get; set; }
        [Required]
        public string? Icon { get; set; }
    }
}
