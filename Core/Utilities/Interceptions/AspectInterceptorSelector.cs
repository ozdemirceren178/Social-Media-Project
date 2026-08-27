using Castle.DynamicProxy;
using Core.Aspects.AutoFac.Exception;
using Core.Aspects.AutoFac.Logging;
using Core.CrossCuttingConcerns.Caching.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Interceptions
{
    public class AspectInterceptorSelector : IInterceptorSelector
    {
        public IInterceptor[]? SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors)
        {         
        var classAttributes = type.GetCustomAttributes<MethodInterceptionBaseAttribute>(true).ToList();
        var methodAttribute = type.GetMethod(method.Name).GetCustomAttributes<MethodInterceptionBaseAttribute>(true).ToList();
        classAttributes.Add(new PerformanceAspect(0)); //her motda uygulanacaklar
        classAttributes.Add(new ExceptionLogAspect(typeof(FileLogger)));
        return classAttributes.OrderBy(x=>x.Priority).ToArray();
        }
        //bir metodun ne kadar çalışıp, ne kadar süreyi belirleyecek.
        
    }
    
}
