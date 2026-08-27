using Castle.DynamicProxy;
using Core.Utilities.Interceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Core.Aspects.AutoFac.Logging
{
    public class TransactionScopeAspet :MethodInterception
    {
        public override void Intercept(IInvocation invocation)
        {
            using (TransactionScope transaction= new TransactionScope())
            {
                //para gönderirken 1000 tl gönder ama bakiyende 900 tl olsun.
                //bu istek nce kontrol ediliyor. 
                //ekleme işlemi yapılırken olmayan durumu yaparsa işlemi iptal ediyoruz.
                try
                {
                    invocation.Proceed();
                    transaction.Complete();
                }
                catch(System.Exception e)
                {
                    transaction.Dispose();
                    throw;
                }
            }
        }
    }
}
