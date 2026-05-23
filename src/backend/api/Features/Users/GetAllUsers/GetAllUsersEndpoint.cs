using Application.Common.Interfaces;
using Application.Users;
using FastEndpoints;

namespace api.Features.Users;

public class GetAllUsersEndpoint(IUserService userService) : EndpointWithoutRequest<IEnumerable<UserDto>>
{
    public override void Configure()
    {
        Get("/users");
        Options(x => x.RequireAuthorization());
        Description(x => x
            .WithName("GetAllUsers")
            .WithSummary("Returns all users"));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await userService.GetAllAsync(ct);
        await HttpContext.Response.SendOkAsync(result, cancellation: ct);
    }
}
