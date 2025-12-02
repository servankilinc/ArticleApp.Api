using Bussines.Abstract;
using Core.Entity;
using Core.RequestResponseDto;
using Core.RequestResponseDto.User;
using Core.Utilities.Result;
using Core.Utilities.Security;
using Core.Utilities.Security.Hashing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Auth
{
    public class AuthManeger : IAuthService
    {
        private readonly IUserService _userService;
        private readonly ITokenHelper _tokenHelper;
 

        public AuthManeger(IUserService userService, ITokenHelper tokenHelper)
        {
            _userService = userService;
            _tokenHelper = tokenHelper;
        }

        public IDataResult<User> Login(LoginRequest loginRequest)
        {
            try
            {
                var user = _userService.GetByMail(loginRequest.Email);

                if (!user.Success || user.Data ==null)
                {
                    return new DataResultError<User>("Email adresine ait bir kullanıcı yok"); 
                }

                if( !HashingHelper.VerifyPasswordHash(loginRequest.Password, user.Data.PasswordHash, user.Data.PasswordSalt))
                {
                    return new DataResultError<User>("Parolar bilgisi hatalı");
                }

                return new DataResultSuccess<User>(user.Data, "Giriş işlemi başarılı");
            }
            catch (Exception)
            {
                return new DataResultError<User>("Giriş işlemi gerçekleştirilemedi"); 
            }
        }

        public IDataResult<AccessToken> CreateAccessToken(User user)
        {
            try
            {
                var user_claims = _userService.GetClaims(user.Id);
                if(user_claims.Success)
                {
                    var user_accessToken = _tokenHelper.CreateToken(user, user_claims.Data);
                    return new DataResultSuccess<AccessToken>(user_accessToken, "Token gönderildi");
                }
                return new DataResultError<AccessToken>("Token oluşturulamadı(claims sağlanamadığı için)"); 
            }
            catch (Exception)
            {
                return new DataResultError<AccessToken>("Token oluşturulamadı"); 
            }
        }

        public IDataResult<User> Register(SigninRequest signinRequest)
        {
            try
            {
                var user = _userService.GetByMail(signinRequest.Email);

                if (user.Data != null)
                {
                    return new DataResultError<User>("Bu mail adresine kayıtlı bir hesap var");
                }

                byte[] pass_salt;
                byte[] pass_hash;
                HashingHelper.CreatePasswordHash(signinRequest.Password, out pass_hash, out pass_salt);

                var new_user = new User()
                {
                    EmailAddress = signinRequest.Email,
                    Name = signinRequest.Name,
                    PasswordSalt = pass_salt,
                    PasswordHash = pass_hash
                };

                _userService.Add(new_user);
                return new DataResultSuccess<User>(new_user, "Yeni kullanıcı sisteme başarıyla kaydedildi");
            }
            catch (Exception)
            {
                return new DataResultError<User>("Yeni kullanıcı kaydedilemedi");
            }
        }

        public IDataResult<User> UpdatePassword(PasswordUpdateRequest passwordUpdateRequest)
        {
            if (!passwordUpdateRequest.New_Password.Trim().Equals(passwordUpdateRequest.New_Password_again.Trim()))
            {
                return new DataResultError<User>("!HATA Girilen parola bilgileri eşleşmiyor");
            }

            var result = _userService.GetByMail(passwordUpdateRequest.Email);
            if (!result.Success)
            {
                return new DataResultError<User>("!HATA Mail bilgisi yanlış");
            }

            var user = result.Data;
            if (!HashingHelper.VerifyPasswordHash(passwordUpdateRequest.Last_Password, user.PasswordHash, user.PasswordSalt))
            {
                return new DataResultError<User>("!HATA Parola bilgisi hatalı");
            } 

            try
            {
                byte[] password_salt;
                byte[] password_hash;
                HashingHelper.CreatePasswordHash(passwordUpdateRequest.New_Password, out password_hash, out password_salt);

                user.PasswordSalt = password_salt;
                user.PasswordHash = password_hash;

                //_userService.Update(user);
                UserPasswordUpdate userPasswordUpdate = new UserPasswordUpdate()
                {
                    UserId= user.Id,
                    PasswordHash=password_hash,
                    PasswordSalt = password_salt,
                };
                _userService.UserPasswordUpdate(userPasswordUpdate);
                return new DataResultSuccess<User>(user, "Parola başarıyla değiştirildi");
            }
            catch (Exception)
            {
                return new DataResultError<User>("!HATA Parola değiştitilemedi");
            }


        }

    }
}
