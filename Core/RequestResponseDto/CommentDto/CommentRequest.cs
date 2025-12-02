using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.CommentDto
{
    public class CommentRequest
    {
        [Required]
        public string? Content { get; set; }  
        [Required]
        public int ArticleId { get; set; }  
        [Required]
        public int _UserId { get; set; }
    }
}
