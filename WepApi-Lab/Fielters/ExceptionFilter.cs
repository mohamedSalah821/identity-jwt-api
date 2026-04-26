using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WepApi_Lab.Fielters
{
 
        public class ExceptionFilter : IExceptionFilter
        {
            public void OnException(ExceptionContext context)
            {
                Console.WriteLine("===== FILTER ERROR =====");
                Console.WriteLine(context.Exception.ToString());

                context.Result = new ObjectResult(new
                {
                    Message = "Something went wrong (Handled by Filter)",
                    StatusCode = (int)HttpStatusCode.InternalServerError
                })
                {
                    StatusCode = 500
                };

                context.ExceptionHandled = true;
            }
        }
    }

