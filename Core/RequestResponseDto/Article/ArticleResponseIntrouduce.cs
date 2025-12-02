using Core.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Article
{
    public class ArticleResponseIntrouduce
    {
        public int Id { get; set; } 
        public string? Title { get; set; }  
        public string? BannerImage { get; set; }
        public DateTime Date { get; set; }
        public int CountFavorite { get; set; }
        public int CountLike { get; set; }
        public int CountDisLike { get; set; }
        public int CountComment { get; set; } 
    }
}
