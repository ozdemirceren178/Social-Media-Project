using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using Web_Presentation.Models;

namespace Web_Presentation.ViewComponents.RightSide
{
    public class _RightSideComponents : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _RightSideComponents(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;

        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var responseMessage = await _httpClientFactory.CreateClient().GetAsync("apiadresi/Topics/getall");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonResponse = await responseMessage.Content.ReadAsStringAsync();
                var apiDataResponse = JsonConvert.DeserializeObject<ApiListDataResponse<Topics>>(jsonResponse);

                var responseArticleMessage = await _httpClientFactory.CreateClient().GetAsync(""); //istekte bulundum
                if (responseArticleMessage.IsSuccessStatusCode)
                {
                    //paylaşılan içeriği aldık
                    var jsonArticleResponse = await responseArticleMessage.Content.ReadAsStringAsync();
                    var apiArticleDataResponse = JsonConvert.DeserializeObject<ApiListDataResponse<ArticleDetail>>(jsonArticleResponse);


                    //paylaşılmışlarda kaç tane varsa sayısını alcaz
                    var groupByTopicTitle = apiArticleDataResponse.Data.GroupBy(x=>x.TopicTitle);
                    var topicArticleCount = apiArticleDataResponse.Data.Select(topic =>
                    {
                        var articleCount = groupByTopicTitle.FirstOrDefault(x => x.Key == topic.TopicTitle)?.Count() ?? 0;
                        return Tuple.Create(topic, articleCount); //her başlıktan kaç tane var onu tuttu
                    }).ToList();
                    return View(topicArticleCount);
                }


                return apiDataResponse.Success ? View(apiDataResponse.Data) : View();
            }
            return View();
        }
    }
}
