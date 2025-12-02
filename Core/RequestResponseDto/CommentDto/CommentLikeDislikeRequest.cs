using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.CommentDto
{
    public class CommentLikeDislikeRequest
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int CommentId { get; set; } 
    }
}
