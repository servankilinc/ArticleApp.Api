using Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto.User
{
    public class UserResponseIntro
    {
        public int Id { get; set; }
        public string? Name { get; set; } 
        public string? ProfileImage { get; set; }
        public DateTime? DateOfJoin { get; set; }
        public string? EmailAddress { get; set; }

    }
}
