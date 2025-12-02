using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.User
{
    public class User_ArticleRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int ArticleId { get; set; }
    }
}
