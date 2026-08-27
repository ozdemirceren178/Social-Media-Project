using Core.Utilities.Result.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Result.Concrete
{
    public class Result : IResult
    { //contructor
        public Result(bool success,string message):this(success) //this ifadws ibir sınıf içindeki proportiyi belirtmek için kullanılır
        {
            message = Message;// sonuc mesajını verir
        }
        public Result(bool success)
        {
            success = Success; //başarılı olup olmadığını belirtr
        }

        public bool Success { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Message { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
