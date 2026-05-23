using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using FastEndpoints;

namespace api.Features.Users;

public class UpdateUserEndpoint(IUserService userService) : Endpoint<UpdateUserRequest, UserDto>
{
    public override void Configure()
    {
        Put("/users/{id}");
        Options(x => x.RequireAuthorization());
        Description(x => x
            .WithName("UpdateUser")
            .WithSummary("Updates a user's details"));
    }

    public override async Task HandleAsync(UpdateUserRequest req, CancellationToken ct)
    {
        try
        {
            var result = await userService.UpdateAsync(req.Id, req.Email, req.FirstName, req.LastName, ct);
            await HttpContext.Response.SendOkAsync(result, cancellation: ct);
        }
        catch (NotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(cancellation: ct);
        }
    }
}
