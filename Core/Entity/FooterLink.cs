using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity
{
    public class FooterLink
    {
        [Key]
        public int Id{ get; set; } 
        public string? Name{ get; set; } 
        public string? ContactLink { get; set; }
        public string? Icon { get; set; }
    }
}
