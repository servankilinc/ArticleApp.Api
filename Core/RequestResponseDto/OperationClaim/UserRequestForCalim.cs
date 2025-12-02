using Core.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.OperationClaim
{
    public class UserRequestForCalim
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int CalimId { get; set; }
    }
}
