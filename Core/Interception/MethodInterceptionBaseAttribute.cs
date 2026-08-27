using Castle.DynamicProxy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interception
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method , AllowMultiple =true, Inherited =true)]
    public abstract class MethodInterceptionBaseAttribute : Attribute, IInterceptor
    {
        public int Priority { get; set; }
        public virtual void Intercept(IInvocation invocation)
        {
            
        }
    }
}
/* 
 MethodInterceptionBaseAttribute = belirli işlemleri gerçkleştirmeye yarayan sınıfım 
[AttributeUsage = sınıfın kullanımını düzeltir. 
 Priority = öncelik belirtir. 
 public virtual void Intercept(IInvocation invocation)
        {
            // metotları sarmalarken özel işlemleri yaptırır.
        }
 */
