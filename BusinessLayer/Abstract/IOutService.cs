using Core.Entities;
using Core.Utilities.Result.Abstract;
using Core.Utilities.Security.JWT;
using Entities.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IOutService
    {
        //Dtolar çalışıcak- veritabanı nesne olarak dto olcak

        IDataResult<User> Register(userForRegisterDTO userForRegistorDto, string password);
        IDataResult<User> Login(userFORLOGINDTO userFORLOGINDTO, string password);
        IDataResult<User> UserExist( string email);//kullanıcı mevcut mu değil mi 

        IDataResult<AccessToken> CreateAccessToken(User user);
    }
}
