using Core.Entities;
using Core.Service;
using Core.Utilities.Result.Abstract;
using Entities.Concrete;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IUserService:IServiceRepository<User>
    {
        //kullancıdan gelecek olanları alır
        IDataResult<List<OperatonClaim>> GetClaims(User user);
        IDataResult<User> GetUserByMail(string email);

        //güncelleme için userDto Kullanıcaz

        IResult UpdateByDto(UserDTO userDTO);

        //litelmeke için;
        IDataResult<List<User>> GetAll();
        IDataResult<List<UserDTO>> GetAllDto();
        IDataResult<User> GetUserById(int userId);
        IDataResult<UserDTO> GetUserDTOById(int userId);//tek tek kullanıcı getirmek için
        IResult DeleteById(int userId);
        IResult AddById(User user);
    }
}
