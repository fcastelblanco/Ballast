using Application.Common.Exceptions;
using Application.Common.Interfaces;
using FastEndpoints;

namespace api.Features.Users;

public class DeleteUserEndpoint(IUserService userService) : Endpoint<DeleteUserRequest, EmptyResponse>
{
    public override void Configure()
    {
        Delete("/users/{id}");
        Options(x => x.RequireAuthorization());
        Description(x => x
            .WithName("DeleteUser")
            .WithSummary("Deletes a user by ID"));
    }

    public override async Task HandleAsync(DeleteUserRequest req, CancellationToken ct)
    {
        try
        {
            await userService.DeleteAsync(req.Id, ct);
            await HttpContext.Response.SendNoContentAsync(cancellation: ct);
        }
        catch (NotFoundException)
        {
            await HttpContext.Response.SendNotFoundAsync(cancellation: ct);
        }
    }
}
