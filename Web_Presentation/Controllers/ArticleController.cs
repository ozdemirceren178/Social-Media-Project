using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using Web_Presentation.Models;

namespace Web_Presentation.Controllers
{
    public class ArticleController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private ArticleController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [Authorize(Roles = "admin")]
        [HttpPost("share-content")]
        public async Task<IActionResult> SharingContent(Article article)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var jsonArticle = JsonConvert.SerializeObject(article);
            var content = new StringContent(jsonArticle, Encoding.UTF8, "application/json");
            //aldığımız veiyi post ile göndermeye çalışırsak hata alırız. 
            //api taralarında token ile yapılmaı gerekiyor.
            //tokenı vurda vermiyoruz. yetkisizi işlem olur.
            //bunun için authcontollera gşt. token al 
            var token = HttpContext.Session.GetString("Token");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",token);
            var responseMessage = await httpClient.PostAsync("apiurl/Articles/add", content);
            if (responseMessage !=null)
            {
                var successUpdatedUser = await GetSharedResponse(responseMessage);
                TempData["Message"] = successUpdatedUser.Message;
                TempData["Success"] = successUpdatedUser.Success;
                return RedirectToAction("Index", "Home");
            }
            return View();
        }


        [Authorize(Roles = "admin")]
        [HttpPost("delete-article")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var httpClient = _httpClientFactory.CreateClient();
           // var jsonArticle = JsonConvert.SerializeObject(article);
           // var content = new StringContent(jsonArticle, Encoding.UTF8, "application/json");
            //aldığımız veiyi post ile göndermeye çalışırsak hata alırız. 
            //api taralarında token ile yapılmaı gerekiyor.
            //tokenı vurda vermiyoruz. yetkisizi işlem olur.
            //bunun için authcontollera gşt. token al 
            var token = HttpContext.Session.GetString("Token");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var responseMessage = await httpClient.DeleteAsync("apiurl/Articles/add//delete" +id);
            if (responseMessage != null)
            {
                var successUpdatedUser = await GetSharedResponse(responseMessage);
                TempData["Message"] = successUpdatedUser.Message;
                TempData["Success"] = successUpdatedUser.Success;
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        //apiden gelen http cevabını alıyor.
        private async Task<ApiDataResponse<Article>> GetSharedResponse(HttpResponseMessage responseMessage)
        {
            var responseContent = await responseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiDataResponse<Article>>(responseContent);
        }
        //deserialize object = jsonu al c#a dönder
        //Success mı, hata mı → bilemezsin
        //Message’ı ayıklamak için string parçalaman gerekir(çok kötü)
        //DeserializeObject, API’den gelen JSON yazısını C#’ın anlayacağı gerçek nesneye çevirmek için yazılır.

        [Authorize(Roles = "admin,user")]
        [HttpPost("update-content")]
        public async Task<IActionResult> UpdateContent(Article article)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var jsonArticle = JsonConvert.SerializeObject(article);
            var content = new StringContent(jsonArticle, Encoding.UTF8, "application/json");
            var token = HttpContext.Session.GetString("Token");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var responseMessage = await httpClient.PostAsync("https://localhost:44347/api/Articles/update", content);
            if (responseMessage.IsSuccessStatusCode)
            {
                var sharedResponse = await GetSharedResponse(responseMessage);
                TempData["Message"] = sharedResponse.Message;
                TempData["Success"] = sharedResponse.Success;
                return RedirectToAction("Index", "Home");

            }
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "admin,user")]
        [HttpGet("getarticlebyid")]
        public async Task<IActionResult> GetUpdateArticle(int id)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var responseMessage = await httpClient.GetAsync("https://localhost:44347/api/Articles/getbyid?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var responseContent = await responseMessage.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<ApiDataResponse<Article>>(responseContent);

                var responseMessage1 = await httpClient.GetAsync("https://localhost:44347/api/Topics/getall");
                if (responseMessage1.IsSuccessStatusCode)
                {
                    var jsonResponse1 = await responseMessage1.Content.ReadAsStringAsync();
                    var apiDataResponse = JsonConvert.DeserializeObject<ApiListDataResponse<Topics>>(jsonResponse1);

                    var response = new ArticleTopicsResponse
                    {
                        Article = data.Data,
                        Topics = apiDataResponse.Data.Where(x => x.Status == true).ToList()
                    };

                    return Json(response);
                }
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
