using BusinessLayer.Abstract;
using BusinessLayer.Constants;
using BusinessLayer.ValidationRules.FluentValidation;
using Core.Aspects.AutoFac.Logging;
using Core.Aspects.AutoFac.Validation;
using Core.CrossCuttingConcerns.Caching.Logger;
using Core.Entities;
using Core.Utilities.Business;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Result.Concrete;
using Core.Utilities.Security.Hashing;
using Core.Utilities.Security.JWT;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using Entities.DTOS;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class AuthManager : IAuthService
    {
        private IUserService _userService;
        private ITokenHelper _tokenHelper;

        //değişiklik yapacağım bir class
        public AuthManager(ITokenHelper tokenHelper, IUserService userService)
        {
            _tokenHelper = tokenHelper;
            _userService = userService;
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(AdminChangePasswordValidator))]
        public IResult AdminChangePassword(ChangePasswordModel changePassword)
        {
            var user = _userService.GetUserByMail(changePassword.Email);

            if (user != null)
            {
                var data = user.Data;
                byte[] passwordHash, passwordSalt;
                HashingHelper.CreatePasswordHash(changePassword.NewPassword, out passwordHash, out passwordSalt);
                data.PasswordHash = passwordHash;
                data.PasswordSalt = passwordSalt;
                _userService.Update(data);
                return new SuccessResult(Messages.PasswordChanged);
            }
            return new ErrorResult(user.Message);
        }



        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(ChangePasswordValidator))]
        public IResult ChangePassword(ChangePasswordModel changePassword)
        {
            var checkedUser = new userFORLOGINDTO
            {
                Email = changePassword.Email,
                Password = changePassword.OldPassword
            };

            var loginResult = Login(checkedUser);

            if (loginResult.Success)
            {
                var user = loginResult.Data;
                byte[] passwordHash, passwordSalt;
                HashingHelper.CreatePasswordHash(changePassword.NewPassword, out passwordHash, out passwordSalt);
                user.PasswordHash = passwordHash;
                user.PasswordSalt = passwordSalt;
                _userService.Update(user);
                return new SuccessResult(Messages.PasswordChanged);
            }
            return new ErrorResult(loginResult.Message);
        }

        

        public IDataResult<AccessToken> CreateAccessToken(User user)
        {
            var claims = _userService.GetClaims(user);
            var accessToken = _tokenHelper.CreateToken(user, claims.Data);
            return new SuccesDataResult<AccessToken>(accessToken, user.FirstName);
        }
        [ValidationAspect(typeof(UserForLoginDtoValidator))]
        [LogAspect(typeof(FileLogger))]
        public IDataResult<User> Login(userFORLOGINDTO userFORLOGINDTO)
        {
            var user = _userService.GetUserByMail(userFORLOGINDTO.Email);
            if (user.Data == null)
            {
                return new ErrorDataResult<User>(Messages.UserNotFound);
            }

            if (!HashingHelper.VerifyPasswordHash(userFORLOGINDTO.Password, user.Data.PasswordHash, user.Data.PasswordSalt))
            {
                return new ErrorDataResult<User>(Messages.PasswordError);
            }
            return new SuccesDataResult<User>(user.Data, Messages.SuccessfullLogin);
        }
        [ValidationAspect(typeof(userForRegisterDTO))]
        public IDataResult<User> Register(userForRegisterDTO userForRegisterDTO, string password)
        {
            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePasswordHash(password, out passwordHash, out passwordSalt);
            var user = new User
            {
                Email = userForRegisterDTO.Email,
                FirstName = userForRegisterDTO.FirstName,
                LastName = userForRegisterDTO.LastName,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                PhoneNumber = userForRegisterDTO.PhoneNumber,
                Status = true,
            };
            _userService.Add(user);
            var registeredUser = _userDal.Get(x => x.Email == user.Email);
            var rulesResult = BusinessRules.Run(CheckIfEmailExist(registeredUser.Email), CheckIfUserClaimExist(registeredUser), CheckIfUserImageExist(registeredUser.Id));
            if (rulesResult != null)
            {
                return new SuccessDataResult<User>(rulesResult.Message);
            }
            return new SuccesDataResult<User>(user, Messages.UserRegistered);
        }

        public IResult UserExist(string email)
        {
            var check = _userService.GetUserByMail(email);
            if (check.Data !=null)
            {
                return new ErrorResult(Messages.UserExist);
            }
            return new SuccessResult();
        }

        IDataResult<Azure.Core.AccessToken> IAuthService.CreateAccessToken(User user)
        {
            throw new NotImplementedException();
        }

        //Business Rules


        private IResult CheckIfEmailExist(string userEmail)
        {
            var result = BaseCheckIfEmailExist(userEmail);
            if (result)
            {
                return new SuccessResult();
            }
            return new ErrorResult(Messages.UserNotFound);
        }

        private IResult CheckIfUserClaimExist(User user)
        {
            var result = _userDal.GetClaims(user);
            if (result.Count() == 0)
            {
                var userOperationClaim = new UserOperationClaim
                {
                    UserId = user.ID,
                    OperationClaimId = 2
                };
                _userOperationClaimDal.Add(userOperationClaim);
                return new SuccessResult();
            }
            return new ErrorResult(Messages.UserExist);
        }

        private IResult CheckIfUserImageExist(int userId)
        {
            var getUserImage = _userImageDal.Get(x => x.UserId == userId);
            if (getUserImage == null)
            {
                UserImage userImage = new UserImage
                {
                    ImagePath = "images/default.jpg",
                    UserId = userId,
                    Date = DateTime.Now
                };
                _userImageDal.Add(userImage);
                return new SuccessResult();
            }
            return new ErrorResult(Messages.UserImageIdExist);
        }

        private bool BaseCheckIfEmailExist(string userEmail)
        {
            return _userDal.GetAll(x => x.Email == userEmail).Any();
        }
    }
}
