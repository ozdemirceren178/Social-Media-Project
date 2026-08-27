using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Security.JWT
{
    public class TokenOptions
    {
        //token geçerlilik süresi gibiş eyler olcak 

        public string Audience { get; set; }//hedef kitlesi, kim
        public string Issuer { get; set; }//token oluşturulan sistem 
        public int AccessTokenExpiration { get; set; } //geçerlilik süresi
        public string SecurityKey { get; set; }//jwt doğrulanma


    }
}
