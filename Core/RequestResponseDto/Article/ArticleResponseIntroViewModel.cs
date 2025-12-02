using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Article
{
    public class ArticleResponseIntroViewModel
    {
        public ArticleResponseIntrouduce Article { get; set; }
        public bool UserLiked { get; set; } = false;
        public bool UserDisLiked { get; set; } = false;
        public bool UserAddedFav { get; set; } = false;
    }
}
