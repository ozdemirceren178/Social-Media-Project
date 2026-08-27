using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class Article : IEntity
    {
        public int Id { get; set; }
        public int TopicId { get; set; } //içerik başlıkları
        public int UserId { get; set; }
        public int? CommentId { get; set; } //? yorum kısmının boş bırakabileceğini gösterir
        public string Content { get; set; }
        public DateTime SharingDate { get; set; }
    }
}
