using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class Tag
    {
        [Key]
        public int Id{ get; set; }
        [Required]
        public string? Content { get; set; }

        public List<Article_Tag>? Article_Tags { get; set; }
    }
}
