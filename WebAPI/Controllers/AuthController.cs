using Bussines.Auth;
using Core.RequestResponseDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("login")]
        public IActionResult Login(LoginRequest loginRequest)
        {
            var result_login = _authService.Login(loginRequest);

            if( !result_login.Success)
            {
                return Ok(result_login);
            }


            var accesToken = _authService.CreateAccessToken(result_login.Data);
            var responseAuth = new AuthResponse();
            responseAuth.success = false;
            if (accesToken.Success)
            {
                responseAuth.accessToken = accesToken.Data;
                responseAuth.UserId = result_login.Data.Id; 
                responseAuth.success = true; 
                return Ok(responseAuth);
            }
            return Ok(responseAuth);
        }


        [HttpPost("signin")]
        public IActionResult Signin(SigninRequest signinRequest)
        {
            var result_register = _authService.Register(signinRequest);

            if (!result_register.Success)
            {
                return BadRequest(result_register.Message);
            }
            var result_token = _authService.CreateAccessToken(result_register.Data);

            if(!result_token.Success )
            {
                return BadRequest(result_token.Message);
            }
            return Ok(result_token.Data);
        }


        [HttpPost("passwordUpdate")]
        public IActionResult PasswordUpdate(PasswordUpdateRequest passwordUpdateRequest)
        {
            if(passwordUpdateRequest.New_Password != null && passwordUpdateRequest.New_Password_again != null)
            {

                if (!passwordUpdateRequest.New_Password.Trim().Equals(passwordUpdateRequest.New_Password_again.Trim()))
                {
                    return BadRequest("Girilen parola bilgileri eşleşmiyor");
                }
                var result_passUpdate = _authService.UpdatePassword(passwordUpdateRequest);

                if (!result_passUpdate.Success)
                {
                    return BadRequest(result_passUpdate.Message);
                }
                return Ok(result_passUpdate.Data);
            }
            else
            {
                return BadRequest("Girilen parola bilgileri eşleşmiyor");
            }
        }


    }
}
