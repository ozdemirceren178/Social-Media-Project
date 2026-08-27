using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Logging;
using Core.CrossCuttingConcerns.Logging.LogNet;
using Core.Utilities.Interceptions;
using Core.Utilities.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Aspects.AutoFac.Exception
{
    //bu metot sayesinde herhangi bir fonksiyonda hata aldığım zaman , hangi fonksiyon hangi parametere,değerleri , her yere tutabiliyorum.
    public class ExceptionLogAspect : MethodInterception
    {
        private LoggerServiceBase _loggerServiceBase; //LOGLAMA ALTYAPISINA ERİŞİLMEZ

        public ExceptionLogAspect(Type loggerService)
        {
            if (loggerService.BaseType != typeof(LoggerServiceBase))
            {
                throw new System.Exception(AspectMessages.WrongLogerType);
            }
            _loggerServiceBase = (LoggerServiceBase)Activator.CreateInstance(loggerService);
        }
        protected LogDetailWithException GetLogDetail(IInvocation ınvocation)
        {
            var logParameters = new List<LogParameter>();

            for (int i = 0; i < ınvocation.Arguments.Length; i++)
            {
                logParameters.Add(new LogParameter
                {
                    Name = ınvocation.GetConcreteMethod().GetParameters()[i].Name,
                    Value = ınvocation.Arguments[i],
                    Type = ınvocation.Arguments[i].GetType().Name,

                });
            }
            var logDetailWithException = new LogDetailWithException
            {
                MethodName = ınvocation.Method.Name,
                LogParameters = logParameters,

            };
            return logDetailWithException;

        }
    }
}
