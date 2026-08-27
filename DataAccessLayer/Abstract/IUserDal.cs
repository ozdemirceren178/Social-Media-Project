using Core.DataAccess;
using Core.Entities;
using Entities.DTOS;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IUserDal: IEntityRepositories<User>
    {
        List<OperatonClaim> GetClaims(User user); //kullanıcı rollerini listele 
        List<UserDTO> GetUserDTOs(Expression<Func<UserDTO,bool>> filter=null
            ); //kullanıcının dto ile bilgilerini getir 
    }

}
