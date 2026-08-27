using Web_Presentation.Models;

namespace Web_Presentation.Controllers
{
    internal class ArticleTopicsResponse
    {
        public Article Article { get; set; }
        public object Topics { get; set; }
    }
}