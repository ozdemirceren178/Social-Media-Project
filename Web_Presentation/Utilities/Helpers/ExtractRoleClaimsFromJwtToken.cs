using Microsoft.AspNetCore.Authentication;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Web_Presentation.Utilities.Helpers
{
    public class ExtractRoleClaimsFromJwtToken
    {
        public static List<string> GetRoleClaims(string jwtToken)
        {
            var hand = new JwtSecurityTokenHandler();
            var jsonToken = hand.ReadToken(jwtToken) as JwtSecurityToken;
            return jsonToken?.Claims.Where(claim => claim.Type == ClaimTypes.Role).Select(claim => claim.Value).ToList();
           
        }
    }
}

//bu sayede rollerimi, value değerlerine göre listelemiş oldum.