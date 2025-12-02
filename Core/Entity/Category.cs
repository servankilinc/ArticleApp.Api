using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Category
    {
        [Key]
        public int Id{ get; set; }
        public string? Name{ get; set; }
        public string? BannerImage{ get; set; }
        public string? Svg{ get; set; }
        public List<Article_Category>? Article_Categories { get; set; }
    }
}
