using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Article_Tag
    {
        public int TagId{ get; set; }
        public Tag? Tag{ get; set; }
        public int ArticleId { get; set; }
        public Article? Article { get; set; }
    }
}
