using Crevya.Application.Features.Authentication.Commands.Login;
using Crevya.Application.Features.Authentication.Commands.Register;
using Crevya.WebApi.Common.Extensions;
using MediatR;

namespace Crevya.WebApi.Endpoints;

public static class AuthEndpoint
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder route)
    {
        var group = route.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", Register)
            .Produces<Guid>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        group.MapPost("/login", Login)
            .Produces<Guid>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> Register(RegisterCommand command, ISender sender)
    {
        var result = await sender.Send(command);

        return result.IsSuccess
            ? result.ToApiResponse()
            : result.ToProblem();
    }

    private static async Task<IResult> Login(LoginCommand command, ISender sender)
    {
        var result = await sender.Send(command);

        if (result.IsFailure) return result.ToProblem();

        // Todo: add refresh token to Cookies

        return result.IsSuccess
            ? result.ToApiResponse()
            : result.ToProblem();
    }
}