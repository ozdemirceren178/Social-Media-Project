using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Result.Abstract
{
    public interface IResult
    {
        //işlem oldu mu olmadımı bir parametre kullanıcıya gönderdil
        bool Success { get; set; }
        string Message { get; set; }

        
    }
}
