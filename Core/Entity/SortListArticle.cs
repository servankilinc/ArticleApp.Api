using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class SortListArticle
    {
        [Key]
        public int Id{ get; set; }
        [Required]
        public string? Text { get; set; }
    }
}
