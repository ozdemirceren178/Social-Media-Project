using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using Web_Presentation.Models;

namespace Web_Presentation.Controllers
{
    public class HomeController : Controller
    {
        [Authorize(Roles ="admin")] //bu idrekt login sayfasýna gidicek ondan sonra, yetkiye göre giricek
        [HttpGet]
        public async Task<IActionResult>  Index()
        {
            var httpClient = new HttpClient();
            var responseMessage = await httpClient.GetAsync(""); //istekte bulundum
            if (responseMessage.IsSuccessStatusCode) //içeriði okudum çeviridm
            {
                ViewData["UserId"] = HttpContext.Session.GetInt32("UserId");
                //session : sunucuda tutulan geçici hafýza. Tarayýcý kapatýlana ya da süre dolana kadar yaþar.
                
                var jsonResponse = await responseMessage.Content.ReadAsStringAsync();
                var apiDataResponse = JsonConvert.DeserializeObject<ApiListDataResponse<ArticleDetail>>(jsonResponse);

                int myArticle = apiDataResponse.Data.Count(x => x.UserId == (int)ViewData["UserId"]);
                HttpContext.Session.SetInt32("MyArticle", myArticle);
                ViewData["MyArticle"] = myArticle;

                return apiDataResponse.Success ? View(apiDataResponse.Data) : (IActionResult)View("Veri Gelmiyor");
            }
            //asycn ile isteði gönderdikten sonra veri geldikten sonra cevap
            
            return View("Veri gelmiyor");
        }
       
    }
}
