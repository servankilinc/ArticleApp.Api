using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Answer
{
    public class AnswerLikeDislikeRequest
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int AnswerId { get; set; } 
    }
}
