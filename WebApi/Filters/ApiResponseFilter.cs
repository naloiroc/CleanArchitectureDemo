using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApi.Common;

namespace WebApi.Filters;

/// <summary>Wraps successful (2xx) action results in the standard <see cref="ApiResponse{T}"/> envelope. Error responses are left untouched and keep the ProblemDetails shape produced by <c>GlobalExceptionHandler</c>.</summary>
public sealed class ApiResponseFilter : IAsyncResultFilter
{
    public Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        switch (context.Result)
        {
            case ObjectResult { Value: IApiResponse or ProblemDetails }:
                break;
            case ObjectResult { StatusCode: null or >= 200 and < 300 } objectResult:
                objectResult.Value = ApiResponse<object>.Success(objectResult.Value);
                break;
            case StatusCodeResult { StatusCode: >= 200 and < 300 }:
                // A 2xx status without a body (e.g. NoContentResult) can't carry the envelope as-is,
                // so it becomes a 200 with an empty payload instead.
                context.Result = new ObjectResult(ApiResponse<object>.Success(null))
                {
                    StatusCode = StatusCodes.Status200OK,
                };
                break;
        }

        return next();
    }
}

