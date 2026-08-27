using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Extentions.Exception
{
    public class ValidationErrorDetails:ErrorDetails
    {
        //bu sınıf doğrulama hatalarını temsil  eder 
        public IEnumerable<ValidationFailure> ValidationErrors { get; set; }
        //IEnumarable kullanılması kodda errors özelliğini farklı koleksiyonlarda kullanılır.
       //Uenumarable tanımladık neden birden fazla hata olabileceği için       
      //Hataları daha ayrıntılı anlamasını sağlıyoruz.
    }
}
