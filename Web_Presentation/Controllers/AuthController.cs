using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using Web_Presentation.Models;
using Web_Presentation.Utilities.Helpers;

namespace Web_Presentation.Controllers
{
    public class AuthController : Controller
    {   //rolleroluştu 
        private const string AdminRole = "admin";
        private const string UserRole = "user";
        private readonly IHttpClientFactory _httpClientFactory; 

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            //gttp isteklerini daha factory hale getrirmek için yaptık
        }

        [HttpGet("giris-yap")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("LoginPost")]//istek yoladık
        public async Task<IActionResult> Login(Userforlogin userforlogin)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var jsonLogin = JsonConvert.SerializeObject(userforlogin);

            StringContent conten = new StringContent(jsonLogin, Encoding.UTF8,"application/json");
            var responseMessage = await httpClient.PostAsync("",conten);

            if (responseMessage.IsSuccessStatusCode)
            {
                //başarılı ise
                var userForLoginSucces = await GetUserForLogin(responseMessage);
                TempData["Message"] = userForLoginSucces.Message; //1 kere kullanılır silinir
                TempData["Succes"] = userForLoginSucces.Success; //1 kere kullanılır silinir
                var jwtToken = userForLoginSucces.Data.Token;
                var roleClaims = ExtractRoleClaimsFromJwtToken.GetRoleClaims(jwtToken);
                var userId = ExtracttUserIdentityFromJwtToken.GetUserIdentityFromJwtToken(jwtToken);

                HttpContext.Session.SetString("Token", jwtToken);
                HttpContext.Session.SetInt32("UserId", userId);

                return await SignInUserByRole(roleClaims);                         
            }
            else
            {
                var userForLoginError = await GetUserForLogin(responseMessage);
                TempData["LoginFail"] = userForLoginError.Message; //1 kere kullanılır silinir
                return RedirectToAction("Login", "Auth");
            }
                
        }
        private async Task<IActionResult> SignInUserByRole(List<string> roleClaims)
        {
            if (roleClaims !=null && roleClaims.Any())
            {
                if (roleClaims.Contains(AdminRole))
                {
                    return await SignInUserByRoleClaims(AdminRole);
                }
                if (roleClaims.Contains(UserRole))
                {
                    return await SignInUserByRoleClaims(AdminRole);
                }
            }
            return RedirectToAction("Login", "Auth");
        }

        private async Task<IActionResult> SignInUserByRoleClaims(string Role)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Role, Role) };
            var userIdentity = new ClaimsIdentity(claims, Role);
            var userPincipal = new ClaimsPrincipal(userIdentity);
            await HttpContext.SignInAsync(userPincipal);
            return RedirectToAction("Index", "Home");
        }

        private async Task<ApiDataResponse<Userforlogin>> GetUserForLogin(HttpResponseMessage responseMessage)
        {
            string responseContent = await responseMessage.Content.ReadAsStringAsync();
            return  JsonConvert.DeserializeObject<ApiDataResponse<Userforlogin>>(responseContent);

        }
    }
}
