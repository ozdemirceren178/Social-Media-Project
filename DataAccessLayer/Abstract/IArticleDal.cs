using Core.DataAccess;
using Core.Entities;
using Entities.Concrete;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IArticleDal : IEntityRepositories<Article>
    {
        List<ArticleDetailDTO> GetArticleDetails(Expression<Func<ArticleDetailDTO,bool>> filter=null);
       //bunu kullanrak
    
    }
}
