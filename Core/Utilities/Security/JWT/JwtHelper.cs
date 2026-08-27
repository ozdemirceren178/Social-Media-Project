using Core.Entities;
using Core.Extentions;
using Core.Utilities.Security.Encription;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Security.JWT
{
    public class JwtHelper : ITokenHelper
    {
        IConfiguration Configuration { get; }
        TokenOptions _tokenOptions;
        DateTime _accessTokenExpiration;

        public JwtHelper(IConfiguration configuration)
        {
            Configuration = configuration;
            _tokenOptions = Configuration.GetSection("TokenOptions").Get<TokenOptions>();
        }
        public AccessToken CreateToken(User user, List<OperatonClaim> operatonClaims)
        {
            _accessTokenExpiration = DateTime.Now.AddMinutes(_tokenOptions.AccessTokenExpiration);
            var securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
            var signingCreadentials = SigninCredentialHelper.CreateSigninCredentials(securityKey);
            var jwt = CreateJwtSecurityToken(_tokenOptions, user, signingCreadentials, operatonClaims);
            var jwtsecurityTokenHandler = new JwtSecurityTokenHandler();
            var token = jwtsecurityTokenHandler.WriteToken(jwt);
            return new AccessToken {Token=token, Expiration=_accessTokenExpiration }; 
        }

        private JwtSecurityToken CreateJwtSecurityToken(TokenOptions tokenOptions, User user, SigningCredentials signingCreadentials, List<OperatonClaim> operatonClaims)
        {
            var jwt = new JwtSecurityToken(
             issuer: _tokenOptions.Issuer,
             audience: _tokenOptions.Audience,
             expires: _accessTokenExpiration,
             notBefore: DateTime.Now,
             claims: SetClaims(user, operatonClaims),
             signingCredentials: signingCreadentials

            );
                return jwt;
        }

        private IEnumerable<Claim> SetClaims(User user, List<OperatonClaim> operatonClaims)
        {
            var claims = new List<Claim>();
            claims.AddNameIdentifier(user.ID.ToString());
            claims.AddEmail(user.Email);
            claims.AddName($"{user.FirstName}{user.LastName}");
            claims.AddRoles(operatonClaims.Select(c=>c.Name).ToArray());
            return claims;
        }
    }
}
