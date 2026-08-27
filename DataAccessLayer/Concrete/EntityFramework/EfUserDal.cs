using Core.DataAccess;
using Core.Entities;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.Content;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete.EntityFramework
{
    public class EfUserDal : EfEntityRepository<User, SocialMediaContext>, IUserDal
    {
        public List<OperatonClaim> GetClaims(User user)
        {
            using (var context = new SocialMediaContext() )
            {
                var result = from operationClaim in context.OperationClaims
                             join userOperationClaim in context.UserOperationClaims
                             on operationClaim.Id equals userOperationClaim.Id
                             where userOperationClaim.UserId == user.ID
                             select new OperatonClaim { Id = userOperationClaim.Id, Name = operationClaim.Name };
             return result.ToList();
            }
        }

        public List<UserDTO> GetUserDTOs(Expression<Func<UserDTO, bool>> filter = null)
        {
            using (var context = new SocialMediaContext())
            {
                var result = from user in context.Users
                             join userImage in context.UserImages on user.ID equals userImage.userId into userImagesGrups
                             from UserImage in userImagesGrups.DefaultIfEmpty()
                            //LEFT JOİN YAPTIK YUKARIDA. BU SOEUGUDA EF TARAFINDAN DESTEKLENE İŞLEM YAPTIK. 2.SATIR DA İD LERE GÖRE BİRLEŞTİR, BUNU OLUŞTURMAYI DA ATADIK.
                            //3. SATIRDA : BU GRUOPS DA OLUŞTURULAN SORGUYA GÖRE ÇALIŞTIR. DEFAULTEMPTY İLE LEFT JOİN SAĞLANDI
                             select new UserDTO
                             {
                                 Id = user.ID,
                                 Email = user.Email,
                                 FirstName = user.FirstName,
                                 LastName = user.LastName,
                                 Gender= user.Gender,
                                 PhoneNumber = user.PhoneNumber,
                                 ImageId = UserImage.id,
                                 ImagePath = UserImage !=null ? UserImage.ImagePath : string.Empty

                             };
                return filter == null ? result.ToList() : result.Where(filter).ToList();
            }
        }
    }
}
