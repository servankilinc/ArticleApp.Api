using Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Category
{
    public class CategoryResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int ArticleCount { get; set; }
        public string? BannerImage { get; set; }
        public string? Svg { get; set; }
    }
}
