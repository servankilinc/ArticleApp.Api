using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.CommentDto
{
    public class CommentResponse
    {
        public int Id { get; set; }
        public string? Content { get; set; }
        public DateTime Date { get; set; }
        public int CountLike { get; set; } 
        public int CountDisLike { get; set; } 
        public int CountAnswer { get; set; }  
        public int ArticleId { get; set; }  
        public int UserId { get; set; }
    }
}
