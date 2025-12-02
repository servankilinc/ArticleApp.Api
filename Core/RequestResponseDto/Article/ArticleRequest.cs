using Core.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Article
{
    public class ArticleRequest
    {
        [Required]
        public string? Title { get; set; }
        [Required]
        public string? Content { get; set; }
        [Required]
        public string? BannerImage { get; set; }
        [Required]
        public int UserId { get; set; }
        public int[]? Categories { get; set; }
        public int[]? Tags { get; set; }
    }
}
