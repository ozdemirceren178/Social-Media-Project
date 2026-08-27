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
    public class TopicManager : ITopicService
    {
        ITopicDal _topicDal;
        public TopicManager(ITopicDal topicDal)
        {
            _topicDal = _topicDal;
        }

        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("ITopicService.Get")]
        public void DeleteTopicDaily()
        {
            var allTopic = _topicDal.GetAll(x => x.Status == true);
            if (allTopic != null)
            {
                foreach (var topic in allTopic)
                {
                    Topic updatedTopic = new Topic
                    {
                        Id = topic.Id,
                        TopicTitle = topic.TopicTitle,
                        Status = false
                    };
                    _topicDal.Update(updatedTopic);
                }
            }

        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(TopicCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("ITopicService.Get")]
        public IResult Add(Topic entity)
        {
            _topicDal.Add(entity);
            return new SuccessResult(Messages.Topic_add);
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("ITopicService.Get")]
        public IResult Delete(int id)
        {
            var deleteTopic = _topicDal.Get(x => x.Id == id);
            if (deleteTopic != null)
            {
                _topicDal.Delete(deleteTopic);
                return new SuccessResult(Messages.Topic_deleted);
            }
            return new ErrorResult(Messages.TopicNotFound);

        }
        [CacheAspect(2)]
        public IDataResult<List<Topic>> GetAll()
        {
            return new SuccesDataResult<List<Topic>>(_topicDal.GetAll(), Messages.Topics_listed);
        }

        public IDataResult<Topic> GetById(int id)
        {
            return new SuccesDataResult<Topic>(_topicDal.Get(x=>x.Id==id), Messages.Topic_listed);
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(TopicCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("ITopicService.Get")]
        public IResult Update(Topic entity)
        {
            _topicDal.Update(entity);
            return new SuccessResult(Messages.Topic_update);
        }

        public IResult Delete(Topic entity)
        {
            throw new NotImplementedException();
        }
    }
}
