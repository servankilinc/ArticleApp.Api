using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Article
    {
        public Article()
        { 
            this.Date = DateTime.Now;
        }

        [Key]
        public int Id { get; set; } 
        public string? Title { get; set; } 
        public string? Content { get; set; } 
        public string? BannerImage { get; set; }
        public DateTime Date { get; set; } 
        public int CountFavorite { get; set; } = 0;
        public int CountLike { get; set; } = 0;
        public int CountDisLike { get; set; } = 0;
        public int CountComment { get; set; } = 0;

        public int _UserId { get; set; }
        //public User? User { get; set; }

        public List<Article_Category> Article_Categories { get; set; }

        public List<Article_Tag>? Article_Tags { get; set; }

        public List<User_Favorie_Article> User_Favorie_Articles { get; set; }

        public List<Comment> Comments { get; set; }

        public List<User_Article_Like> User_Article_Likes { get; set; }
        public List<User_Article_DisLike> User_Article_DisLikes { get; set; }
        
    }
}
