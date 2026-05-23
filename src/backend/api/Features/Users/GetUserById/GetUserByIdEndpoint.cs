using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using FastEndpoints;

namespace api.Features.Users;

public class GetUserByIdEndpoint(IUserService userService) : Endpoint<GetUserByIdRequest, UserDto>
{
    public override void Configure()
    {
        Get("/users/{id}");
        Options(x => x.RequireAuthorization());
        Description(x => x
            .WithName("GetUserById")
            .WithSummary("Returns a single user by ID"));
    }

    public override async Task HandleAsync(GetUserByIdRequest req, CancellationToken ct)
    {
        try
        {
            var result = await userService.GetByIdAsync(req.Id, ct);
            await HttpContext.Response.SendOkAsync(result, cancellation: ct);
        }
        catch (NotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(cancellation: ct);
        }
    }
}
