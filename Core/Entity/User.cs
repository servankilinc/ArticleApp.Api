using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class User
    {
        public User()
        {
            this.DateOfJoin = DateTime.Now;
        }

        [Key]
        public int Id{ get; set; }
        public string? Name { get; set; } 
        public string? ProfileImage { get; set; }
        public DateTime? DateOfJoin { get; set; }
        public string? EmailAddress { get; set;}
        public byte[] PasswordSalt { get; set;}
        public byte[] PasswordHash { get; set;}

        public List<UserOperationClaim> UserOperationClaims{ get; set; }

        //public List<Article> Articles { get; set; }

        public List<User_Favorie_Article> User_Favorie_Articles { get; set; }

        public List<User_Article_Like> User_Article_Likes { get; set; }
        public List<User_Article_DisLike> User_Article_DisLikes { get; set; }


        //public List<Comment> Comments { get; set; }
        //public List<Answer> Answers { get; set; }

        public List<User_Comment_Like> User_Comment_Likes { get; set; }
        public List<User_Comment_DisLike> User_Comment_DisLikes { get; set; }

        public List<User_Answer_Like> User_Answer_Likes { get; set; }
        public List<User_Answer_DisLike> User_Answer_DisLikes { get; set; }

    }
}
