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
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class UserManager : IUserService
    {
        private readonly IUserDal _userDal;
        private readonly IUserImageService _userImageService;
        private readonly IArticleService _articleService;
        private readonly IUserOperationClaimService _userOperationClaimService;
        private readonly ICommentService _commentService;

        public UserManager(IUserDal userDal, IUserImageService userImageService, IArticleService articleService, IUserOperationClaimService userOperationClaimService, ICommentService commentService)
        {
            _userDal = userDal;
            _userImageService = userImageService;
            _articleService = articleService;
            _userOperationClaimService = userOperationClaimService;
            _commentService = commentService;
        }

        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult Add(User entity)
        {
            var rules = BusinessRules.Run(CheckIfEmailExist(entity.Email));
            if (rules != null)
            {
                return rules;
            }
            _userDal.Add(entity);
            return new SuccessResult(Messages.UserAdd);
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult Delete(User entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserExist(entity.ID));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var deleteResult = _userDal.Get(x=>x.ID==entity.ID);
            _userDal.Delete(deleteResult);
            return new SuccessResult(Messages.UserDeleted);
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult DeleteById(int userId)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserExist(userId));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var deleteResult = _userDal.Get(x => x.ID == userId);
            _userDal.Delete(deleteResult);
            _userImageService.DeleteAllImagesOfUserByUserId(userId);

            var userArticles = _articleService.GetArticleDetailsByUserId(userId);
            foreach (var item in userArticles.Data)
            {
                _articleService.Delete(item.Id);
            }

            _commentService.AllCommentDeleteByUserId(userId);

            var userClaims = _userOperationClaimService.GetAllByUserId(userId);
            foreach (var item in userClaims.Data)
            {
                _userOperationClaimService.Delete(item.UserId, item.OperationClaim);
            }
            return new SuccessResult(Messages.UserDeleted);
        }
        [CacheAspect(2)]
        public IDataResult<List<User>> GetAll()
        {
            return new SuccesDataResult<List<User>>(_userDal.GetAll(), Messages.UsersListed);
        }

        [CacheAspect(2)]
        public IDataResult<List<UserDTO>> GetAllDto()
        {
            return new SuccesDataResult<List<UserDTO>>(_userDal.GetUserDTOs(), Messages.UsersListed);
        }

        public IDataResult<User> GetById(int id)
        {
            var user = _userDal.Get(x=>x.ID==id);
            if (user !=null)
            {
                return new SuccesDataResult<User>(user, Messages.UsersListed);
            }
            return new ErrorDataResult<User>(Messages.UserNotExist);
        }

        public IDataResult<List<OperatonClaim>> GetClaims(User user)
        {
            var ruleResult = BusinessRules.Run(CheckIfUserExist(user.ID));
            if (ruleResult != null)
            {
                return new ErrorDataResult<List<OperatonClaim>>(ruleResult.Message);
            }
            return new SuccesDataResult<List<OperatonClaim>>(_userDal.GetClaims(user));
        }

        public IDataResult<User> GetUserByMail(string email)
        {
            return new SuccesDataResult<User>(_userDal.Get(x=>x.Email== email));
        }

        public IDataResult<UserDTO> GetUserDTOById(int userId)
        {
            //ıd ye göre dtodan veri getiricek
            return new SuccesDataResult<UserDTO>(_userDal.GetUserDTOs(x=>x.Id==userId).SingleOrDefault(), Messages.UsersListed);
        }

        [LogAspect(typeof(FileLogger))]
        // [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult Update(User entity)
        {
            var result = BusinessRules.Run(CheckIfUserExist(entity.ID),CheckIfEmailAvaliable(entity.Email));
            if (result != null)
            {
                return result;
            }
            _userDal.Update(entity);
            return new SuccessResult(Messages.UserUpdated);
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [ValidationAspect(typeof(UserValidator))]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult UpdateByDto(UserDTO userDTO)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserExist(userDTO.Id), CheckIfEmailAvaliable(userDTO.Email));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var updateUser = _userDal.Get(x=>x.ID==userDTO.Id&& x.Email== userDTO.Email);
            if (updateUser == null)
            {
                return new ErrorResult(Messages.UserNotFound);
            }
            updateUser.FirstName = userDTO.FirstName;
            updateUser.LastName = userDTO.LastName;
            updateUser.Email = userDTO.Email;
            updateUser.Gender = userDTO.Gender;
            updateUser.PhoneNumber = userDTO.PhoneNumber;

            _userDal.Update(updateUser);
            return new SuccessResult(Messages.UserUpdated);
        }
        

        //BusinessRules

        private IResult CheckIfUserExist(int userId)
        {
            var result = _userDal.GetAll(x => x.ID == userId).Any();
            if (!result)
            {
                return new ErrorResult(Messages.UserNotExist);
            }
            return new SuccessResult();
        }

        //Mail kontrolü
        private IResult CheckIfEmailExist(string userEmail)
        {
            var result = BaseCheckIfEmailExist(userEmail);
            if (result)
            {
                return new ErrorResult(Messages.UserEmailExist);
            }
            return new SuccessResult();

        }

        //kullanıcı e poste geçerliliği 
        private IResult CheckIfEmailAvaliable(string userEmail)
        {
            var result = BaseCheckIfEmailExist(userEmail);
            if (!result)
            {
                return new ErrorResult(Messages.userEmailNotAvailable);
            }
            return new SuccessResult();
        }

        private bool BaseCheckIfEmailExist(string userEmail)
        {
            return _userDal.GetAll(x=>x.Email==userEmail).Any();
        }

        public IDataResult<User> GetUserById(int userId)
        {
            throw new NotImplementedException();
        }

        public IResult AddById(User user)
        {
            throw new NotImplementedException();
        }
    }
}
