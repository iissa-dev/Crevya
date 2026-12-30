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

        group.MapPost("/logout", Logout)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

    }

    private static async Task<IResult> Register(RegisterCommand command, ISender sender)
    {
        var result = await sender.Send(command);

        return result.IsSuccess
            ? result.ToApiResponse()
            : result.ToProblem();
    }

    private static async Task<IResult> Login(LoginCommand command, ISender sender, HttpResponse response, IWebHostEnvironment env)
    {
        var result = await sender.Send(command);

        if (result.IsFailure) return result.ToProblem();

        response.Cookies.Append(
            "refresh_token",
            result.Value.RefreshToken,
            GetRefreshTokenCookieOptions(env, result.Value.RefreshTokenExpiresAt));

        return result.IsSuccess
            ? result.ToApiResponse()
            : result.ToProblem();
    }

    private static async Task<IResult> Logout(ISender sender, HttpRequest request, HttpResponse response, IWebHostEnvironment env)
    {
        string? refreshToken = null;

        if (request.Cookies.TryGetValue("refresh_token", out var cookieToken) && !string.IsNullOrWhiteSpace(cookieToken))
        {
            refreshToken = cookieToken.Trim();
        }

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            var command = new LogoutCommand(refreshToken);
            var result = await sender.Send(command);

            if (result.IsFailure) return result.ToProblem();
        }

        var logoutOptions = new CookieOptions
        {
            Path = "/",
            Secure = true,
            SameSite = SameSiteMode.None,
            HttpOnly = true
        };

        response.Cookies.Delete("refresh_token", logoutOptions);

        return TypedResults.Ok(ApiResponse<bool>.Success(true));
    }

    private static CookieOptions GetRefreshTokenCookieOptions(IWebHostEnvironment env, DateTime expiresAt)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = expiresAt,
            Path = "/",
            MaxAge = TimeSpan.FromDays(7),
        };

        return options;
    }
}