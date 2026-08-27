using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Validation;
using Core.Utilities.Interceptions;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Aspects.AutoFac.Validation
{
    public class ValidationAspect:MethodInterception
    {
        private Type _validatioType;

        public ValidationAspect(Type validatioType)
        {
            //kullanıcıın veri eklerken veya güncellerken şarta takılması.
            if (!typeof(IValidator).IsAssignableFrom(validatioType))
            {
                throw new System.Exception("Bu bir doğrulama sınıfı değil");
            }
            _validatioType = validatioType;
        }
        protected override void OnBefore(IInvocation invocation)
        {
            var validator = (IValidator)Activator.CreateInstance(_validatioType);
            var entityType = _validatioType.BaseType.GetGenericArguments()[0];
            var entites = invocation.Arguments.Where(x=>x.GetType()==entityType);
            foreach (var entity in entites)
            {
                ValidationTool.Validate(validator, entity);
            }

        }
    }
}
