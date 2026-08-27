using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Result.Concrete
{
    public class ErrorDataResult<T> : DataResult<T>
    {
        public ErrorDataResult(T data, bool success) : base(data, success)
        {
        }
        public ErrorDataResult(T data) : base(data, true)
        {
        }
        public ErrorDataResult(string message) : base(default, true, message)
        {
        }
        public ErrorDataResult() : base(default, true)
        {
        }

       
    }
}
