using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class User_Comment_DisLike
    { 
        public int UserId { get; set; }
        public User? User { get; set; }
        public int CommentId { get; set; }
        public Comment? Comment { get; set; }
       
    }
}
