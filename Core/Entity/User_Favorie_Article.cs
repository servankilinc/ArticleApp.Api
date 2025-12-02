using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class User_Favorie_Article
    {
        public User_Favorie_Article()
        {
            this.FavoriSelectDate = DateTime.Now;
        }
        public int UserId { get; set; } 
        public User? User{ get; set; }
        public int ArticleId{ get; set; }
        public Article? Article{ get; set; }
        public DateTime FavoriSelectDate { get; set; }
    }
}
