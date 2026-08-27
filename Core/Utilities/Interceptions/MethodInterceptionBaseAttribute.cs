using Castle.DynamicProxy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Interceptions
{
    public abstract class MethodInterceptionBaseAttribute : Attribute, IInterceptor
    {
       
        public int Priority { get; set; } //method önceliğini belirler 
        public virtual void Intercept(IInvocation invocation)
        {
            //sarmalama işlemi sırasında özel olayları gerçekleşir 
        }
        //methodları çalıştırmadan önce veya sonra belirli işlemleri gerçekleştirmek için kullanılır.
        
    }
}
