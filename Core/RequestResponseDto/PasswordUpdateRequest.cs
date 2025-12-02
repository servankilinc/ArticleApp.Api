using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto
{
    public class PasswordUpdateRequest
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        [Required]
        [MinLength(6)]
        [MaxLength(32)]
        public string? Last_Password { get; set; }
        [Required]
        [MinLength(6)]
        [MaxLength(32)]
        public string? New_Password { get; set; }
        [Required]
        [MinLength(6)]
        [MaxLength(32)]
        public string? New_Password_again { get; set; }
    }
}
