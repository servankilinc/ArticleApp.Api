using Core.Entity;
using Core.RequestResponseDto;
using Core.Utilities.Result;
using Core.Utilities.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Auth
{
    public interface IAuthService
    {
        IDataResult<User> Login(LoginRequest loginRequest);
        IDataResult<User> Register(SigninRequest signinRequest);
        IDataResult<User> UpdatePassword(PasswordUpdateRequest passwordUpdateRequest);
        IDataResult<AccessToken> CreateAccessToken(User user);
    }
}
