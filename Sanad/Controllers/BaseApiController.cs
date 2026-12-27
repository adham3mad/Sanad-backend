using Microsoft.AspNetCore.Mvc;
using Sanad.Application.Common;

namespace Sanad.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult FromResult(Result result)
    {
        if (result.IsSuccess)
            return Ok(new ApiResponse { Success = true, Message = result.Message });

        return MapError(result.ErrorType, result.Message);
    }

    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(new ApiResponse<T> { Success = true, Message = result.Message, Data = result.Data });

        return MapError(result.ErrorType, result.Message);
    }

    private IActionResult MapError(ErrorType errorType, string? message) =>
        errorType switch
        {
            ErrorType.Validation => BadRequest(new ApiResponse { Success = false, Message = message }),
            ErrorType.NotFound => NotFound(new ApiResponse { Success = false, Message = message }),
            ErrorType.Conflict => Conflict(new ApiResponse { Success = false, Message = message }),
            ErrorType.Unauthorized => Unauthorized(new ApiResponse { Success = false, Message = message }),
            ErrorType.Forbidden => Forbid(),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                new ApiResponse { Success = false, Message = message ?? "An error occurred." })
        };
}
