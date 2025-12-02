using Core.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.OperationClaim
{
    public class ClaimRequest
    {
        [Required]
        public string? Name { get; set; } 
    }
}
