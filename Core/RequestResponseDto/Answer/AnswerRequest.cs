using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Answer
{
    public class AnswerRequest
    {
        [Required]
        public string? Content { get; set; }
        [Required] 
        public int _UserId { get; set; }
        [Required] 
        public int CommentId { get; set; } 
    }
}
