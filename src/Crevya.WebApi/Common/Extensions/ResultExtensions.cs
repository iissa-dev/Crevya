using Crevya.Domain.Common;

namespace Crevya.WebApi.Common.Extensions;

public static class ResultExtensions
{
    public static IResult ToApiResponse<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return TypedResults.Ok(ApiResponse<T>.Success(result.Value));

        var error = result.Error;
        return TypedResults.Json(ApiResponse<T>.Failure(error),
        statusCode: error.StatusCode);
    }

    public static IResult ToApiResponse(this Result result)
    {
        if (result.IsSuccess)
            return TypedResults.Ok(ApiResponse<bool>.Success());

        var error = result.Error;
        return TypedResults.Json(ApiResponse<bool>.Failure(error),
        statusCode: error.StatusCode);
    }

    public static IResult ToProblem(this Result result)
    {
        return result.Error.Type switch
        {
            ErrorType.NotFound => Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found",
                detail: result.Error.Description),

            ErrorType.Conflict => Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: result.Error.Description),

            ErrorType.Unauthorized => Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Unauthorized",
                detail: result.Error.Description),

            ErrorType.InternalServerError => Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error",
                detail: result.Error.Description
            ),

            _ => Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Bad Request",
                detail: result.Error.Description)
        };
    }
}

public sealed record ApiResponse<T>(bool IsSuccess, T? Data, Error? Error)
{
    public static ApiResponse<T> Success(T data) => new(true, data, null);
    public static ApiResponse<T> Success() => new(true, default, null);
    public static ApiResponse<T> Failure(Error error) => new(false, default, error);
}