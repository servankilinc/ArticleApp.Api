using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Article_Category
    {
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int ArticleId { get; set; }
        public Article? Article { get; set; }
    }
}
