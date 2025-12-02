using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Article
{
    public class ArticleTagRequest
    {
        [Required]
        public int ArticleId { get; set; }
        [Required]
        public int TagId { get; set; }
    }
}
