using Core.RequestResponseDto.CommentDto;
using Core.RequestResponseDto.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Answer
{
    public class AnswerResponseViewModel
    {
        public AnswerResponse Answer{ get; set; }
        public UserResponseIntro User { get; set; }
        public bool UserLiked { get; set; } = false;
        public bool UserDisLiked { get; set; } = false;
    }
}
