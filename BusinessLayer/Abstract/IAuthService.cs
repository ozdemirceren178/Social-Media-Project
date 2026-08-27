using Azure.Core;
using Core.Entities;
using Core.Utilities.Result.Abstract;
using Entities.DTOS;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IAuthService
    {
        //DTOLARI GÖSTERİCEM 
        IDataResult<User> Register(userForRegisterDTO userForRegisterDto, string passowrd);
        IDataResult<User> Login(userFORLOGINDTO userForLoginDto);
        IResult UserExist(string email);
        IResult ChangePassword(ChangePasswordModel changePassword);
        IResult AdminChangePassword(ChangePasswordModel changePassword);

        IDataResult<AccessToken> CreateAccessToken(User user);

    }
}
