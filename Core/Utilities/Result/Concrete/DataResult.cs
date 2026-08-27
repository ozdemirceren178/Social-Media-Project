using Core.Utilities.Result.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Result.Concrete
{
    public class DataResult<T>:Result,IDataResult<T>
    {
        public DataResult(T data,bool success) : base(success)//başka bir sınıfın tapıcı bloğuna erişmek için base kullandım, mevcut sınıfta olsaydı this kullanırdım
        {
            Data = data;
        }

        public DataResult (T data, bool success, string message) : base(success, message)
        {
            Data = data;
        }

        public T Data { get; }

    }
}
