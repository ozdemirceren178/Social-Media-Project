using BusinessLayer.Abstract;
using BusinessLayer.BusinessAspect.Autofac;
using BusinessLayer.Constants;
using Core.Aspects.AutoFac.Caching;
using Core.Aspects.AutoFac.Logging;
using Core.Aspects.AutoFac.Validation;
using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Logger;
using Core.Entities;
using Core.Utilities.Business;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Result.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class UserOperationClaimManager : IUserOperationClaimService
    {
        private readonly IUserOperationClaimDal _userOperationClaimDal;

        public UserOperationClaimManager(IUserOperationClaimDal userOperationClaimDal)
        {
            _userOperationClaimDal = userOperationClaimDal;
        }
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(UserOperationValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IUserOperationClaimService.Get")]
        public IResult Add(UserOperationClaim userOperationClaim)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserOperationClaimIdExist(userOperationClaim.UserId, userOperationClaim.OperationClaim));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _userOperationClaimDal.Add(userOperationClaim);
            return new SuccessResult(Messages.UserAdd);
        }

        private IResult[] CheckIfUserOperationClaimIdExist(int userId, object operationClaimId)
        {
            throw new NotImplementedException();
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserOperationClaimService.Get")]
        public IResult Delete(int id, int claimId)
        {
            var deletedClaim = _userOperationClaimDal.Get(x => x.UserId == userId && x.OperationClaim == claimId);
            if (deletedClaim != null)
            {
                _userOperationClaimDal.Delete(deletedClaim);
                return new SuccessResult(Messages.UserDeleted);
            }
            return new ErrorResult(Messages.UserNotFound);
        }
        [CacheAspect(2)]
        public IDataResult<List<UserOperationClaim>> GetAll()
        {
            return new SuccesDataResult<List<UserOperationClaim>>(_userOperationClaimDal.GetAll(), Messages.UsersListed);
        }

        public IDataResult<List<UserOperationClaim>> GetAllByUserId(int id)
        {
            return new SuccesDataResult<List<UserOperationClaim>>(_userOperationClaimDal.GetAll(x => x.UserId == id), Messages.UsersListed);
        }
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(UserOperationValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IUserOperationClaimService.Get")]
        public IResult Update(UserOperationClaim userOperationClaim)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserOperationClaimIdExist(userOperationClaim.UserId, userOperationClaim.OperationClaim));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _userOperationClaimDal.Update(userOperationClaim);
            return new SuccessResult(Messages.UserUpdated);
        }

        //Business Rules

        private IResult CheckIfUserOperationClaimIdExist(int userId, int claimId)
        {
            var result = _userOperationClaimDal.GetAll(x => x.UserId == userId && x.OperationClaim == claimId).Any();
            if (result)
            {
                return new ErrorResult(Messages.UserClaimExist);
            }
            return new SuccessResult();
        }
    }
}
