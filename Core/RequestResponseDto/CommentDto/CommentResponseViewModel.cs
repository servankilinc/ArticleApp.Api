using Core.RequestResponseDto.Article;
using Core.RequestResponseDto.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.CommentDto
{
    public class CommentResponseViewModel
    {
        public CommentResponse Comment{ get; set; }
        public UserResponseIntro User{ get; set; }
        public bool UserLiked { get; set; } = false;
        public bool UserDisLiked { get; set; } = false;
    }
}
