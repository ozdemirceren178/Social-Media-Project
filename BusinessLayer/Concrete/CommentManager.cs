using BusinessLayer.Abstract;
using BusinessLayer.BusinessAspect.Autofac;
using BusinessLayer.Constants;
using BusinessLayer.ValidationRules.FluentValidation;
using Core.Aspects.AutoFac.Caching;
using Core.Aspects.AutoFac.Logging;
using Core.Aspects.AutoFac.Validation;
using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Logger;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Result.Concrete;
using DataAccessLayer.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class CommentManager : ICommentService
    {
        ICommentDal _commentDal;
        public CommentManager(ICommentDal commentDal)
        {
            _commentDal = commentDal;
        }
        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [ValidationAspect(typeof(CommentValidator))]
        [CacheRemoveAspect("IComemntService.Get")]
        public IResult Add(Comment entity)
        {
            _commentDal.Add(entity);
            return new SuccessResult(Messages.Comment_add);
        }
        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IComemntService.Get")]
        public IResult AllCommentDeleteByUserId(int id)
        {
            var deleteComments = _commentDal.GetAll(x => x.UserId == id);
            if (deleteComments != null)
            {
                foreach (var item in deleteComments)
                {
                    var comment = new Comment
                    {
                        UserId = item.UserId,
                        ArticleId = item.ArticleId,
                        CommentDate = item.CommentDate,
                        CommentText = item.CommentText,
                        Id = item.Id,
                        status = item.status,
                    };
                    _commentDal.Delete(comment);

                }
                return new SuccessResult(Messages.Comment_delete);
            }
            return new SuccessResult(Messages.Comment_delete);
        }
        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("ICommentService.Get")]
        public IResult Delete(int  id)
        {
            var deleteComment = _commentDal.Get(x => x.Id == id);
            if (deleteComment != null)
            {
                _commentDal.Delete(deleteComment);

                return new SuccessResult(Messages.Comment_delete);
            }
            return new ErrorResult(Messages.Comment_delete);
        }

        public IResult Delete(Comment entity)
        {
            throw new NotImplementedException();
        }

        [CacheAspect(1)]
        public IDataResult<List<Comment>> FalseComment()
        {
            return new SuccesDataResult<List<Comment>>(_commentDal.GetAll(x => x.Status == false), Messages.FalseComment);
        }
        [CacheAspect(1)]
        public IDataResult<List<Comment>> GetAll()
        {
            return new SuccesDataResult<List<Comment>>(_commentDal.GetAll(), Messages.comment_listed);
        }        

        public IDataResult<List<Comment>> GetbyArticleId(int id)
        {
            return new SuccesDataResult<List<Comment>>(_commentDal.GetAll(x => x.ArticleId == id), Messages.comment_listed);
        }

        public IDataResult<Comment> GetById(int id)
        {
            return new SuccesDataResult<Comment>(_commentDal.Get(x => x.Id == id), Messages.comment_listed);
        }

        public IDataResult<List<Comment>> NotSeen(int id)
        {
            throw new NotImplementedException();
        }

        [CacheAspect(1)]
        public IDataResult<List<Comment>> TrueComment()
        {
            return new SuccesDataResult<List<Comment>>(_commentDal.GetAll(x => x.Status == true), Messages.FalseComment);
        }
        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [ValidationAspect(typeof(CommentValidator))]
        [CacheRemoveAspect("IComemntService.Get")]
        public IResult Update(Comment entity)
        {
            var updatedComment = _commentDal.Get(x => x.Id == entity.Id);
            if (updatedComment != null)
            {
                _commentDal.Update(entity);
                return new SuccessResult(Messages.Comment_update);
            }
            return new ErrorResult(Messages.CommentNotFound);
        }
    }


}
