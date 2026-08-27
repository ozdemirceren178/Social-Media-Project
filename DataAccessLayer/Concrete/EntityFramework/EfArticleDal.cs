using Core.DataAccess;
using Core.Entities;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.Content;
using Entities.Concrete;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete.EntityFramework
{
    public class EfArticleDal : EfEntityRepository<Article, SocialMediaContext>, IArticleDal
    {
        public List<ArticleDetailDTO> GetArticleDetails(Expression<Func<ArticleDetailDTO, bool>> filter = null)
        {
            using (var context=new SocialMediaContext())
            {
                var result = from A in context.Articles
                             join T in context.Topics
                             on A.TopicId equals T.Id
                             join U in context.Users
                             on A.UserId equals U.ID
                             select new ArticleDetailDTO
                             {
                                 Id = A.Id,
                                 TopicId = A.TopicId,
                                 TopicTitle = T.TopicTitle,
                                 Content = A.Content,
                                 UserId = A.UserId,
                                 SharingDate= A.SharingDate.ToShortDateString(),
                                 Username = U.FirstName + " " + U.LastName,
                                 CommentDetailDtos = ((from C in context.Comments
                                                       join User in context.Users on C.UserId equals User.ID
                                                       where (A.Id == C.ArticleId)
                                                       select new CommentDetailDto
                                                       {
                                                           Id = C.Id,
                                                           ArticleId = C.ArticleId,
                                                           CommentText = C.CommentText,
                                                           UserId = C.UserId,
                                                           Username = User.FirstName + " " + User.LastName,
                                                           CommentDate = C.CommentDate
                                                       }).ToList()).Count == 0 ? new List<CommentDetailDto> { new CommentDetailDto { Id = -1, ArticleId =- 1, CommentText = "Henüz yorum yapılmadı", CommentDate= DateTime.Now,UserId = -1, Username = "" } }
                                                       : (from C in context.Comments join User in context.Users on C.UserId equals User.ID
                                                          where (A.Id == C.ArticleId)
                                                          select new CommentDetailDto
                                                          {
                                                              Id = C.Id,
                                                              ArticleId = C.ArticleId,
                                                              CommentText = C.CommentText,
                                                              UserId = C.UserId,
                                                              Username = User.FirstName + " " + User.LastName,
                                                              CommentDate = C.CommentDate
                                                          }).ToList()
                                                     };
                return filter == null ? result.ToList() : result.Where(filter).ToList();
            }
        }
    }
}
