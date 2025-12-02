using Core.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Security.Jwt
{
    public class JwtHelper:ITokenHelper
    {
        private readonly TokenOptions _tokenOptions;
        private readonly DateTime _accessTokenExpiration;

        public JwtHelper(IOptions<TokenOptions> configuration)
        {
            _tokenOptions = configuration.Value; 
            _accessTokenExpiration = DateTime.Now.AddMinutes(_tokenOptions.AccessTokenExpiration);
        }


        public AccessToken CreateToken(User _user,List<OperationClaim> _operationClaims)
        {
            SecurityKey my_security_key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOptions.SecurityKey));
            SigningCredentials my_signing_credentials = new SigningCredentials(my_security_key, SecurityAlgorithms.HmacSha256Signature);

            var jwt = new JwtSecurityToken(
                issuer:_tokenOptions.Issuer,
                audience:_tokenOptions.Audience,
                expires:_accessTokenExpiration,
                notBefore:DateTime.Now,
                signingCredentials:my_signing_credentials,
                claims:setRoles(_user, _operationClaims)
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return new AccessToken
            {
                Token= token,
                Expiration = _accessTokenExpiration,
            };
        }


        private IEnumerable<Claim> setRoles(User user, List<OperationClaim> operationClaims)
        {
            var claims = new List<Claim>();

            claims.AddNameIdentifier( user.Id.ToString());
            claims.AddEmail( user.EmailAddress);
            claims.AddName( user.Name);
            claims.AddRoles( operationClaims.Select(oc => oc.Name).ToArray() );
           
            return claims;
        }
    }
}
