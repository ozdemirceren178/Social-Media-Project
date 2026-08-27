namespace Web_Presentation.Models
{
    public class Article
    {
        public int TopicId { get; set; } //içerik başlıkları
        public int UserId { get; set; }
        public int? CommentId { get; set; } //? yorum kısmının boş bırakabileceğini gösterir
        public string Content { get; set; }
        public DateTime SharingDate { get; set; }
    }
}
