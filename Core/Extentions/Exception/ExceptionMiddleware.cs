using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Core.Extentions.Exception
{
    public class ExceptionMiddleware
    {
        //uygulama içindeki hataları ele alır.buna uygun yanıt oluşturur
        //daha anlamlı cevap alınır. daha rahat oluşturur.
        RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            //RequestDelegate = http taleplerini işler. bir sonraki işleyciye bağlar 
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            //http işlemek için çağrılır.
            try
            {
                await _next(httpContext);
            }
            catch(System.Exception e )
            {
                await HandleExceptionAsync(httpContext,e);
            }
        }

        private async Task HandleExceptionAsync(HttpContext httpContext, System.Exception e)
        {
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            string message = "Internal server error";

            if (e.GetType()==typeof(ValidationException))
            {
                message = "Bad request"; //yani 400 
                httpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                IEnumerable<ValidationFailure> validationErrors = ((ValidationException)e).Errors;

                await httpContext.Response.WriteAsync(new ValidationErrorDetails()
                {
                    StatausCode = 400,
                    Message = message,
                    ValidationErrors= validationErrors
                }.ToString());                                           
            }
            if (e.GetType()==typeof(UnauthorizedAccessException))
            {
                message = "Unauthorized";
                httpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await httpContext.Response.WriteAsync(new ErrorDetails()
                {
                    StatausCode = httpContext.Response.StatusCode,
                    Message = message,
                }.ToString());
            }
            await httpContext.Response.WriteAsync(new ErrorDetails
            {
                StatausCode = httpContext.Response.StatusCode,
                Message = message,
            }.ToString());
        }
        
    }
}
