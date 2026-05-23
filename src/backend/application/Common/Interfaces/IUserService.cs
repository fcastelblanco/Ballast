using Application.Users;

namespace Application.Common.Interfaces;

public interface IUserService
{
    Task<AuthTokenDto> RegisterAsync(string email, string password, string firstName, string lastName, CancellationToken ct = default);
    Task<AuthTokenDto> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken ct = default);
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserDto> UpdateAsync(Guid id, string? email, string? firstName, string? lastName, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
