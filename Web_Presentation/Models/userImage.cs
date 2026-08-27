namespace Web_Presentation.Models
{
    public class userImage
    {
        public int Id { get; set; }
        public int userId { get; set; }
        public IFormFile ImagePath { get; set; }
        public DateTime Date { get; set; }

    }
}
