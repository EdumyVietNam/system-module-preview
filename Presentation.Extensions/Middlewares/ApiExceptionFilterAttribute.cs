using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Extensions.Middlewares
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            var exception = context.Exception;

            context.Result = new ObjectResult(new
            {
                message = exception.Message,
                statusCode = 500
            })
            {
                StatusCode = 500
            };

            context.ExceptionHandled = true;
        }
    }
}
