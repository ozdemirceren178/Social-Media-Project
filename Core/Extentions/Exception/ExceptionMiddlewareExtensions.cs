using Microsoft.AspNetCore.Builder;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Extentions.Exception
{
    public static class ExceptionMiddlewareExtensions
    {
        public static void ConfigureCustomExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware < ExceptionMiddleware >();
        }
        //exceptionlara ek oalrak uygulamma başlama sırasında clası ayarlar. uygulamya ekler. uygulama özelliştirilmiş şekilde işlenir. 
        // 
    }
}
