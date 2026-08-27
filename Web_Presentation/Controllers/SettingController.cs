using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Web_Presentation.Models;

namespace Web_Presentation.Controllers
{
    
    public class SettingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;//kullanıcı bilgileri
       
        public SettingController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("hesap-bilgilerim")]
        public async Task<IActionResult> AccountSetting()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var responseMessage = await _httpClientFactory.CreateClient().GetAsync("apiden gelen/getbyid?id="+userId); //istekte bulundum
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonResponse = await responseMessage.Content.ReadAsStringAsync();
                var apiDataResponse = JsonConvert.DeserializeObject<ApiDataResponse<userDto>>(jsonResponse);
                return apiDataResponse.Success ? View(apiDataResponse.Data) : (IActionResult)View("Veri gelmiyor");
            }
            
            return View("Veri gelmiyor");
        }

        [HttpPost("bilgileri-guncelle")]
        public async Task<IActionResult> UpdateAccountSetting(userDto userDto)
         {
            var jsonUserDto = JsonConvert.SerializeObject(userDto);
            var content = new StringContent(jsonUserDto, Encoding.UTF8, "application/json");
            var responseMessage = await _httpClientFactory.CreateClient().PostAsync("apidengelen/Users/update",content);

            if (responseMessage.IsSuccessStatusCode)
            {
                var successUpdatedUser = await GetUpdateUserResponseMessage(responseMessage);
                TempData["Message"] = successUpdatedUser.Message;
                TempData["Success"] = successUpdatedUser.Success;
                return RedirectToAction("AccountSetting", "Settings");
            }
            else
            {
                var successUpdatedUser = await GetUpdateUserResponseMessage(responseMessage);
                TempData["Message"] = successUpdatedUser.Message;
                TempData["Success"] = successUpdatedUser.Success;
                return View();
            }
        }

        [HttpPost("hesap-bilgilerim")]
        public async Task<IActionResult> UpdateUserImage(userImage userImage)
        {
         //requeste dosyayı gönderdik  
            if (userImage.ImagePath !=null)
            {
                using (var formContent = new MultipartFormDataContent())
                {
                    formContent.Add(new StringContent(userImage.Id.ToString()), "Id");
                    formContent.Add(new StringContent(userImage.userId.ToString()), "UserId");
                    formContent.Add(new StringContent(userImage.ImagePath.FileName), "ImagePath");
                    formContent.Add(new StreamContent(userImage.ImagePath.OpenReadStream())
                    {
                        Headers =
                        {
                            ContentLength= userImage.ImagePath.Length,
                            ContentType = new MediaTypeHeaderValue(userImage.ImagePath.ContentType)
                        }
                    }, "ImageFile", userImage.ImagePath.FileName);
                    var httpClient = _httpClientFactory.CreateClient();
                    var token = HttpContext.Session.GetString("Token");
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var responseMessage = await _httpClientFactory.CreateClient().PostAsync("apidengelen/update", formContent);
                    var successUpdateUserImage = await GetUpdateUserResponseMessage(responseMessage);
                    TempData["Message"] = successUpdateUserImage.Message;
                    TempData["Success"] = successUpdateUserImage.Success;
                    return RedirectToAction("AccountSetting", "Settings");

                }
            }
            return RedirectToAction("AccountSetting", "Settings");

        }

        private async Task<ApiDataResponse<userDto>> GetUpdateUserResponseMessage(HttpResponseMessage responseMessage)
        {
            var responseContent = await responseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiDataResponse<userDto>>(responseContent);
        }
    }
}
