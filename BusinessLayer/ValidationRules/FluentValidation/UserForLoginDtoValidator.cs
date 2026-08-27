using Entities.DTOS;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules.FluentValidation
{
    public class UserForLoginDtoValidator : AbstractValidator<userFORLOGINDTO>
    {
        public UserForLoginDtoValidator()
        {
            RuleFor(x=>x.Email).NotEmpty();
            RuleFor(x=>x.Email).NotNull();
            RuleFor(x=>x.Email).EmailAddress();

            RuleFor(x => x.Password).NotEmpty();
            RuleFor(x => x.Password).NotNull();
            RuleFor(x => x.Password).MinimumLength(8);
            RuleFor(x => x.Password).MaximumLength(25);


        }
    }
}
