using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto
{
    public class LoginRequest
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Parola girmelisiniz")]
        [MinLength(6, ErrorMessage = "6 karakterden fazla girmelisiniz")]
        [MaxLength(32, ErrorMessage ="En fazla 32 karakter girebilirsiniz" )]
        public string? Password { get; set; }
    }
}
