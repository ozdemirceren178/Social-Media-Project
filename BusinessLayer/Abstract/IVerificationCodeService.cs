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
    public interface IVerificationCodeService
    {
        IResult SendVerifyCode(VerificationCodeDto verificationCode);
        IResult CheckVerifyCode(VerificationCodeDto verificationCode);
        IResult SendCodeForgotPassword(ResetPassword resetPassword);
        IResult CheckCodeForgotPassword(ResetPassword resetPassword);
        IResult DeleteVerifyCode(int userId);
    }

}
