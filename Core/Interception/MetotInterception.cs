using Castle.DynamicProxy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interception
{
    public class MetotInterception : MethodInterceptionBaseAttribute
    {
        //çalışmadan önceki çalışacak işlemleri yazdık 
        protected virtual void OnBefore(IInvocation invocation) { }
        protected virtual void OnAfter(IInvocation invocation) { }
        protected virtual void OnException(IInvocation invocation, System.Exception e) { } //method çalışırken hataları 
        protected virtual void OnSuccess(IInvocation invocation) { }
        protected virtual void Intercept(IInvocation invocation)
        {
            //çaılışmada önce ve sonra işlem gerçekleşir. çalışma sırasında hatavarsa cath çalışır.
            var isSuccess = true;
            OnBefore(invocation);
            try
            {
                invocation.Proceed();
            }
            catch (Exception e)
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
        }
    }
}
