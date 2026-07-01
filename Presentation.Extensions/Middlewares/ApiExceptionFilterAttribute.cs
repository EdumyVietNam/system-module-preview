using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Extensions
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        private readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;

        public ApiExceptionFilterAttribute()
        {
            _exceptionHandlers = new Dictionary<Type, Action<ExceptionContext>>
            {
                { typeof(ValidationException), HandleValidationException },
                { typeof(NotFoundException), HandleNotFoundException },
                { typeof(UnauthorizedAccessException), HandleUnauthorizedAccessException },
                { typeof(BadHttpRequestException), HandleInternalServerErrorException }
            };
        }

        public override void OnException(ExceptionContext context)
        {
            HandleException(context);
            base.OnException(context);
        }

        private void HandleException(ExceptionContext context)
        {
            Type type = context.Exception.GetType();
            if (_exceptionHandlers.ContainsKey(type))
            {
                _exceptionHandlers[type].Invoke(context);
                return;
            }

            if (!context.ModelState.IsValid)
            {
                HandleInvalidModelStateException(context);
                return;
            }

            HandleUnknownException(context);
        }

        private void HandleValidationException(ExceptionContext context)
        {
            ValidationException? exception = context.Exception as ValidationException;
            ValidationProblemDetails details = new ValidationProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Detail = exception?.Message
            };

            context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status400BadRequest, details);
            context.ExceptionHandled = true;
        }

        private void HandleInvalidModelStateException(ExceptionContext context)
        {
            ValidationException? exception = context.Exception as ValidationException;
            ValidationProblemDetails details = new ValidationProblemDetails(context.ModelState)
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Detail = exception?.Message
            };

            context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status400BadRequest, details);
            context.ExceptionHandled = true;
        }

        private void HandleNotFoundException(ExceptionContext context)
        {
            throw new NotImplementedException();
        }

        private void HandleUnauthorizedAccessException(ExceptionContext context)
        {
            UnauthorizedAccessException? exception = context.Exception as UnauthorizedAccessException;
            ProblemDetails details = new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                Detail = exception?.Message
            };
            context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status401Unauthorized, details);
            context.ExceptionHandled = true;
        }

        private void HandleForbiddenAccessException(ExceptionContext context)
        {
            Exception exception = context.Exception;
            ProblemDetails details = new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Forbidden",
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                Detail = exception?.Message
            };

            context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status403Forbidden, details);
            context.ExceptionHandled = true;
        }

        private void HandleInternalServerErrorException(ExceptionContext context)
        {
            Exception exception = context.Exception;
            ProblemDetails details = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Detail = exception?.Message
            };

            context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status500InternalServerError, details);
            context.ExceptionHandled = true;
        }

        private void HandleUnknownException(ExceptionContext context)
        {
            Exception exception = context.Exception;
            ProblemDetails details = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An error occurred while processing your request.",
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Detail = exception?.Message
            };

            context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status500InternalServerError, details);
            context.ExceptionHandled = true;
        }
    }
}
