using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Comment
    {
        public Comment()
        {
             this.Date = DateTime.Now;
        }
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Content { get; set; }
        public DateTime Date { get; set; }
        public int CountLike { get; set; } = 0;
        public int CountDisLike { get; set; } = 0;
        public int CountAnswer { get; set; } = 0;

        public int ArticleId { get; set; }
        public Article? Article { get; set; }

        public int _UserId { get; set; }
        //public User? User{ get; set; }

        public List<Answer> Answers { get; set; }

        public List<User_Comment_Like> User_Comment_Likes { get; set; }
        public List<User_Comment_DisLike> User_Comment_DisLikes { get; set; }
    }
}
