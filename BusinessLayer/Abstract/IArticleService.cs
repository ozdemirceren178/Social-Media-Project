using Core.Service;
using Core.Utilities.Result.Abstract;
using Entities.Concrete;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IArticleService:IServiceRepository<Article>
    {
        IDataResult<List<ArticleDetailDTO>> GetArticleDetails();
        IDataResult<List<ArticleDetailDTO>> GetArticleDetailsByUserId(int id);
        IDataResult<ArticleDetailDTO> GetArticleDetailsById(int id);

    }
}
