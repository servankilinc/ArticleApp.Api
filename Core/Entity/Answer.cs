using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Answer
    {
        public Answer()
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

        public int _UserId { get; set; }
        //public User? User { get; set; }

        public int CommentId { get; set; }
        public Comment? Comment { get; set; }


        public List<User_Answer_Like> User_Answer_Likes { get; set; }
        public List<User_Answer_DisLike> User_Answer_DisLikes { get; set; }
    }
}
