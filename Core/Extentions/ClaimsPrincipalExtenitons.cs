using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Core.Extentions
{
    public static class ClaimsPrincipalExtenitons
    {
        //bir kullanıcının sahip olduğu yetki ve rolleri belirliyoruz
        /*  
         kullanıcılara yetkili oldukları alanda işlem yapabilirler. yetkileri olmazsa ekrana yazı gelcek
         */ 
        public static List<string> Claims(this ClaimsPrincipal claimsPrincipal, string claimType)
        {
            //ekstradan metod kullanma ek foksiyonlaar yazıyoruz. 
            var result = claimsPrincipal?.FindAll(claimType)?.Select(x => x.Value).ToList();
            return result;
        }

        public static List<string> ClaimRoles(this ClaimsPrincipal claimsPrincipal)
        {
            return claimsPrincipal?.Claims(ClaimTypes.Role);
        }
    }
}
