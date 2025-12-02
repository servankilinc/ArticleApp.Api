using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.Answer
{
    public class AnswerResponse
    {
        public int Id { get; set; } 
        public string? Content { get; set; }
        public DateTime Date { get; set; }
        public int CountLike { get; set; } 
        public int CountDisLike { get; set; }
        public int CommentId { get; set; }
        public int UserId { get; set; } 
    }
}
