using Castle.DynamicProxy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Interceptions
{
    public class MethodInterception : MethodInterceptionBaseAttribute
    {
        //method çalışırken gerçkeleşecek olayları belirtir
        protected virtual void OnBefore(IInvocation invocation) { } //çalışmadan önceki
        protected virtual void OnAfter(IInvocation invocation) { }//çalıştktan sonra, 
        protected virtual void OnException(IInvocation invocation, Exception e) { }//çalışırken oluşan hata
        protected virtual void OnSuccess(IInvocation invocation) { }//başarıyla çalışırsa 
        public override void Intercept(IInvocation invocation)
        {
            var isSuccess = true;
            OnBefore(invocation);
            try
            {
                invocation.Proceed();
            }
            catch(Exception e)
            {
                isSuccess = false;
                OnException(invocation, e);
                throw;
            }
            finally
            {
                if (isSuccess)
                {
                    OnSuccess(invocation);
                }
            }
            OnAfter(invocation);
        }




    }
}
