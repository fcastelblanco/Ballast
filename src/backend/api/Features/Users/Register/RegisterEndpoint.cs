using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using FastEndpoints;

namespace api.Features.Users;

public class RegisterEndpoint(IUserService userService) : Endpoint<RegisterRequest, AuthTokenDto>
{
    public override void Configure()
    {
        Post("/auth/register");
        AllowAnonymous();
        Description(x => x
            .WithName("Register")
            .WithSummary("Register a new user and receive a JWT token"));
    }

    public override async Task HandleAsync(RegisterRequest req, CancellationToken ct)
    {
        try
        {
            var result = await userService.RegisterAsync(req.Email, req.Password, req.FirstName, req.LastName, ct);
            await HttpContext.Response.SendOkAsync(result, cancellation: ct);
        }
        catch (DuplicateEmailException ex)
        {
            ThrowError(ex.Message, 400);
        }
    }
}
