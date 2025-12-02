using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Article
{
    public class ArticleLikeDislikeRequest
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int ArticleId{ get; set; }
    }
}
