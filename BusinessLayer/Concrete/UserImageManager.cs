using BusinessLayer.Abstract;
using BusinessLayer.BusinessAspect.Autofac;
using BusinessLayer.Constants;
using Core.Aspects.AutoFac.Caching;
using Core.Aspects.AutoFac.Logging;
using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Logger;
using Core.Entities;
using Core.Utilities.Business;
using Core.Utilities.Helper;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Result.Concrete;
using DataAccessLayer.Abstract;
using Microsoft.AspNetCore.Http;
using IResult = Core.Utilities.Result.Abstract.IResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class UserImageManager : IUserImageService
    {
        private readonly IUserImageDal _userImageDal;

        public UserImageManager(IUserImageDal userImageDal)
        {
            _userImageDal = userImageDal;
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserImageService.Get")]
        public IResult Add(IFormFile file, int userId)
        {
            IResult rulesResult = BusinessRules.Run(CheckIfUserImageLimitExceeded(userId));
            //
            if (rulesResult != null)
            {
                return rulesResult;
            }
            //gelen görseli ekleme. upload ile yükleme yapıcak.
            var imageResult = FileHelper.Upload(file);
            if (!imageResult.Success)
            {
                return new ErrorResult(imageResult.Message);
            }

            UserImage userImage = new UserImage
            {
                ImagePath = imageResult.Message,
                userId = userId,
                Date = DateTime.Now
            };

            _userImageDal.Add(userImage);
            return new SuccessResult(Messages.UserImageAdded);
        }

        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserImageService.Get")]
        public IResult Delete(UserImage userImage)
        {//modelden gelecek image silicek.önce kontrol edicel
            IResult rulesResult = BusinessRules.Run(CheckIfUserImageIdExist(userImage.id));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            var deletedImage = _userImageDal.Get(c => c.id == userImage.id);
            var result = FileHelper.Delete(deletedImage.ImagePath);
            if (!result.Success)
            {
                return new ErrorResult(Messages.ErrorDeletingImage);
            }
            _userImageDal.Delete(deletedImage);
            return new SuccessResult(Messages.UserImageDeleted);
        }


        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserImageService.Get")]
        public IResult DeleteAllImagesOfUserByUserId(int userId)
        {//tüm hepsini silebilir. yukarıdaki tek tek silme
            var deletedImages = _userImageDal.GetAll(c => c.userId == userId);
            if (deletedImages == null)
            {
                return new ErrorResult(Messages.NoPictureOfTheUser);
            }
            foreach (var deletedImage in deletedImages)
            {
                _userImageDal.Delete(deletedImage);
                FileHelper.Delete(deletedImage.ImagePath);
            }
            return new SuccessResult(Messages.UserImageDeleted);
        }
        [CacheAspect(2)]
        public IDataResult<List<UserImage>> GetAll()
        {
            return new SuccesDataResult<List<UserImage>>(_userImageDal.GetAll(), Messages.UserImagesListed);
        }

        public IDataResult<UserImage> GetById(int imageId)
        {
            return new SuccesDataResult<UserImage>(_userImageDal.Get(c => c.id == imageId), Messages.UserImageListed);
        }

        public IDataResult<List<UserImage>> GetUserImages(int userId)
        {
            var checkIfUserImage = CheckIfUserHasImage(userId);
            var images = checkIfUserImage.Success
                ? checkIfUserImage.Data
                : _userImageDal.GetAll(c => c.userId == userId);
            return new SuccesDataResult<List<UserImage>>(images, checkIfUserImage.Message);

        }
        [LogAspect(typeof(FileLogger))]
        [SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserImageService.Get")]
        public IResult Update(UserImage userImage, IFormFile file)
        {//önce görsle var mı ? kaç tane var ? bunları hesaplıyoruz. 
            IResult rulesResult = BusinessRules.Run(CheckIfUserImageIdExist(userImage.id),
                CheckIfUserImageLimitExceeded(userImage.userId));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            var updatedImage = _userImageDal.Get(c => c.id == userImage.id);
            var result = FileHelper.Update(file, updatedImage.ImagePath);
            if (!result.Success)
            {
                return new ErrorResult(Messages.ErrorUpdatingImage);
            }
            userImage.userId = userImage.userId;
            userImage.ImagePath = result.Message;
            userImage.Date = DateTime.Now;
            _userImageDal.Update(userImage);
            return new SuccessResult(Messages.UserImageUpdated);
        }

        //Business Rules

        private IResult CheckIfUserImageLimitExceeded(int userId)
        { //kullanıcının ne kadar görseli var hesaplıyoruz. 
            int result = _userImageDal.GetAll(c => c.userId == userId).Count; //hangiisinden kaç tane olduğunu hesaplıycak.
            if (result >= 1)
            {
                return new ErrorResult(Messages.UserImageLimitExceeded);
            }
            return new SuccessResult();
        }

        private IDataResult<List<UserImage>> CheckIfUserHasImage(int userId)
        {
            string logoPath = "/images/default.jpg";
            bool result = _userImageDal.GetAll(c => c.userId == userId).Any();
            if (!result)
            {
                List<UserImage> imageList = new List<UserImage>
                {
                    new UserImage
                    {
                        ImagePath = logoPath,
                        userId = userId,
                        Date = DateTime.Now
                    }
                };
                return new SuccesDataResult<List<UserImage>>(imageList, Messages.GetDefaultImage);
            }
            return new ErrorDataResult<List<UserImage>>(new List<UserImage>(), Messages.UserImagesListed);
        }

        private IResult CheckIfUserImageIdExist(int imageId)
        {
            var result = _userImageDal.GetAll(c => c.id == imageId).Any();
            if (!result)
            {
                return new ErrorResult(Messages.UserImageIdNotExist);
            }
            return new SuccessResult();
        }
    }
}
