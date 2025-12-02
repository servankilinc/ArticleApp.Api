using Core.Utilities.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RequestResponseDto
{
    public class AuthResponse
    {
        public int UserId{ get; set; }
        public AccessToken? accessToken{ get; set; }
        public bool success{ get; set; }
    }
}
