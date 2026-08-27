namespace Web_Presentation.Models
{
    public class ArticleDetail
    {
        public int Id { get; set; }
        public int TopicId { get; set; }
        public int UserId { get; set; }
        public string TopicTitle { get; set; }
        public string Content { get; set; }
        public string Username { get; set; }
        public string SharingDate { get; set; }
        public List<CommentDetail> CommentDetails { get; set; }

    }
}
