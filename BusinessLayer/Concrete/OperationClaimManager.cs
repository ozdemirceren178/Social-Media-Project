using BusinessLayer.Abstract;
using BusinessLayer.BusinessAspect.Autofac;
using BusinessLayer.Constants;
using BusinessLayer.ValidationRules.FluentValidation;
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
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class OperationClaimManager : IOperationClaimService
    {
        private readonly IOperationClaimDal _operationClaimDal;
        public OperationClaimManager(IOperationClaimDal operationClaimDal)
        {
            _operationClaimDal = operationClaimDal;
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(OperationCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IOperationClaimService.Get")]
        public IResult Add(OperatonClaim entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfOperationClaimIdExist(entity.Name));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _operationClaimDal.Add(entity);
            return new SuccessResult(Messages.ClaimAdd);
        }
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(OperationCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IOperationClaimService.Get")]
        public IResult Delete(int id)
        {
            var deletedClaim = _operationClaimDal.Get(x => x.Id == id);
            if (deletedClaim != null)
            {
                _operationClaimDal.Delete(deletedClaim);
                return new SuccessResult(Messages.ClaimDeleted);
            }
            return new ErrorResult(Messages.ClaimNotFound);
        }
        [CacheAspect(5)]
        public IDataResult<List<OperatonClaim>> GetAll()
        {
            return new SuccesDataResult<List<OperatonClaim>>(_operationClaimDal.GetAll(), Messages.ClaimsListed);
        }

        [CacheAspect(5)]
        public IDataResult<List<ClaimDto>> GetClaimByUsers(int claimId)
        {
            return new SuccesDataResult<List<ClaimDto>>(_operationClaimDal.GetClaims(x => x.OperationClaimId == claimId), Messages.ClaimsListed);
        }
        public IDataResult<OperatonClaim> GetById(int id)
        {
            return new SuccesDataResult<OperatonClaim>(_operationClaimDal.Get(x => x.Id == id), Messages.ClaimListed);
        }

        public IDataResult<List<ClaimDto>> GetClaimsById(int claimId)
        {
            return new SuccesDataResult<List<ClaimDto>>(_operationClaimDal.GetClaims(x => x.OperationClaimId == claimId), Messages.ClaimsListed);
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(OperationCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IOperationClaimService.Get")]
        public IResult Update(OperatonClaim entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfOperationClaimIdExist(entity.Name));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _operationClaimDal.Update(entity);
            return new SuccessResult(Messages.ClaimAdd);
        }
        //Business Rules
        private IResult[] CheckIfOperationClaimIdExist(string claim)
        {
            var result = _operationClaimDal.GetAll(u => u.Name.ToLower() == claim.ToLower()).Any();
            if (result)
            {
                return new ErrorResult(Messages.ClaimExist);
            }
            return new SuccessResult();
        }

        public IResult Update(OperatonClaim entity)
        {
            throw new NotImplementedException();
        }

        public IResult Delete(OperatonClaim entity)
        {
            throw new NotImplementedException();
        }

        IDataResult<List<ClaimDto>> IOperationClaimService.GetClaimsById(int claimId)
        {
            throw new NotImplementedException();
        }
    }
}
