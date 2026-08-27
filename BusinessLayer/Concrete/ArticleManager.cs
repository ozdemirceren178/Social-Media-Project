using BusinessLayer.Abstract;
using BusinessLayer.BusinessAspect.Autofac;
using BusinessLayer.Constants;
using Core.Aspects.AutoFac.Caching;
using Core.Aspects.AutoFac.Logging;
using Core.Aspects.AutoFac.Validation;
using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Logger;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Result.Concrete;
using DataAccessLayer.Abstract;
using Entities.Concrete;
using Entities.DTOS;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class ArticleManager : IArticleService
    {

        IArticleDal _articleDal;

        public ArticleManager(IArticleDal articleDal)
        {
            _articleDal = articleDal;
        }
        [SecuredOperation("admin,user")]//bu işlemin yetkisini yapacakalr
        //[ValidationAspect(typeof(ArticleValidator))]
        [CacheRemoveAspect("IArticleService.Get")]//belli süre bellekte tutma
        /* bu br aspect
         //kısıtlamalardan geçiyorsa burası çalııcak onu sağlıyor.
        //yapı gerçekleşmeden önce doğrulama sağlıyor */
        [LogAspect(typeof(FileLogger))] //bir yorum eklendiğinde logla

        public IResult Add(Article entity)
        {
            _articleDal.Add(entity);
            return new SuccessResult(Messages.Article_add);
        }
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IArticleService.Get")]
        public IResult Delete(int id)
        {
            var deleteArticle = _articleDal.Get(x=>x.Id==id);
            _articleDal.Delete(deleteArticle);
            return new SuccessResult(Messages.Article_delete);
        }
        [CacheAspect(10)]
        public IDataResult<List<Article>> GetAll()
        {
            return new SuccesDataResult<List<Article>>(_articleDal.GetAll(),Messages.Articles_Listed);     
        }

        [CacheAspect(10)]
        //içerik gelmezse burda sıkıntı vardır.
        public IDataResult<List<ArticleDetailDTO>> GetArticleDetails()
        {
            return new SuccesDataResult<List<ArticleDetailDTO>>(_articleDal.GetArticleDetails(), Messages.ArticleWithDetailListed);
        }

        public IDataResult<ArticleDetailDTO> GetArticleDetailsById(int id)
        {
            throw new NotImplementedException();
        }

        public IDataResult<List<ArticleDetailDTO>> GetArticleDetailsByUserId(int id)
        {
            throw new NotImplementedException();
        }

        [CacheAspect(10)]
        public IDataResult<Article> GetById(int id)
        {
            return new SuccesDataResult<Article>(_articleDal.Get(x => x.Id == id), Messages.Article_Listed);
        }

        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IArticleService.Get")]
        public IResult Update(Article entity)
        {
            _articleDal.Update(entity);
            return new SuccessResult(Messages.Article_update);
        }
    }

}
