using System.Collections;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Model;

namespace Presentation.Extensions
{
    public static class MiddlewareContext
    {
        public static IActionResult ModifyContentResult(int statusCode, object content)
        {
            string resultData = ModifyResult(statusCode, content);
            ContentResult response = new ContentResult
            {
                StatusCode = statusCode,
                Content = resultData,
                ContentType = "application/json"
            };

            return response;
        }

        private static string ModifyResult(int statusCode, object body)
        {
            ResultModel result = new ResultModel();
            result.Success = IsSuccess(statusCode);
            result.Data = body;
            if (result.Success == false)
            {
                if (body is string message)
                {
                    result.Error = message;
                }
                else if (body is ProblemDetails problemDetails)
                {
                    result.Error = problemDetails?.Detail;
                    if (string.IsNullOrEmpty(result.Error) && problemDetails is ValidationProblemDetails validationProblemDetails)
                    {
                        foreach (var error in validationProblemDetails.Errors.Values)
                        {
                            result.Error += string.Join(", ", error);
                        }
                    }
                }
                else if (body is SerializableError serializableError)
                {
                    var serializableErrorValue = serializableError.Values.FirstOrDefault();
                    if (serializableErrorValue is IEnumerable enumerable)
                    {
                        var errors = enumerable.Cast<object>().Select(x => x?.ToString());
                        result.Error = string.Join(", ", errors);
                    }
                }
                else if (body is ResultErrorModel errorModel)
                {
                    result.Error = errorModel.Message;
                    result.Data = errorModel.Data;
                }
            }

            var options = new JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            return JsonSerializer.Serialize(result, options);
        }

        private static bool IsSuccess(int status)
        {
            return status == StatusCodes.Status200OK
                || status == StatusCodes.Status201Created
                || status == StatusCodes.Status202Accepted
                || status == StatusCodes.Status204NoContent;
        }
    }
}
