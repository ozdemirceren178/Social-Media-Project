using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOS
{
    //içerik ve yorumlar gelicek
    public class ArticleDetailDTO: IDto
    {
        public int Id { get; set; }
        public int TopicId { get; set; }
        public int UserId { get; set; }
        public string? UserImage { get; set; }
        public string TopicTitle { get; set; }
        public string Content { get; set; }
        public string Username { get; set; }
        public string SharingDate { get; set; }

        public List<CommentDetailDto> CommentDetailDtos { get; set; }
    }

   
}
