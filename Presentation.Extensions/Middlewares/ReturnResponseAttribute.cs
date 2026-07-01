using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Extensions
{
    public class ReturnResponseAttribute : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ObjectResult originResult)
            {
                context.HttpContext.Response.ContentType = "application/json";
                int statusCode = originResult.StatusCode ?? StatusCodes.Status200OK;
                context.Result = MiddlewareContext.ModifyContentResult(statusCode, originResult.Value);
            }
            else
            {
                base.OnResultExecuting(context);
            }
        }
    }
}
