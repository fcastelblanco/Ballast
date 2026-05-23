using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using FastEndpoints;

namespace api.Features.Users;

public class LoginEndpoint(IUserService userService) : Endpoint<LoginRequest, AuthTokenDto>
{
    public override void Configure()
    {
        Post("/auth/login");
        AllowAnonymous();
        Description(x => x
            .WithName("Login")
            .WithSummary("Authenticate and receive a JWT token"));
    }

    public override async Task HandleAsync(LoginRequest req, CancellationToken ct)
    {
        try
        {
            var result = await userService.LoginAsync(req.Email, req.Password, ct);
            await HttpContext.Response.SendOkAsync(result, cancellation: ct);
        }
        catch (InvalidCredentialsException)
        {
            await HttpContext.Response.SendUnauthorizedAsync(cancellation: ct);
        }
    }
}
