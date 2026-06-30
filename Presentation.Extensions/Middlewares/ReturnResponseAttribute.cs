using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Extensions.Middlewares
{
    public class ReturnResponseAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Result is ObjectResult objectResult)
            {
                context.Result = new ObjectResult(new
                {
                    statusCode = objectResult.StatusCode ?? 200,
                    data = objectResult.Value,
                    message = "Success"
                })
                {
                    StatusCode = objectResult.StatusCode ?? 200
                };
            }
        }
    }
}
