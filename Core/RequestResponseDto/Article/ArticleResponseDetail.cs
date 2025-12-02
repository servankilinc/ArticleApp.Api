using Core.Entity;
using Core.RequestResponseDto.Category;
using Core.RequestResponseDto.Tag;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Article
{
    public class ArticleResponseDetail
    {
        public int Id { get; set; } 
        public string? Title { get; set; } 
        public string? Content { get; set; } 
        public string? BannerImage { get; set; }
        public DateTime Date { get; set; }

        public int CountFavorite { get; set; }
        public int CountLike { get; set; }
        public int CountDisLike { get; set; }
        public int CountComment { get; set; }

        public bool userLiked { get; set; }
        public bool userDisLiked { get; set; }

        public List<CategoryResponse> Categories { get; set; }
        public List<TagResponse> Tags { get; set; }

    }
}
