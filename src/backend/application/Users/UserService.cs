using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;

namespace Application.Users;

public class UserService(
    IUserRepository repository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService) : IUserService
{
    public async Task<AuthTokenDto> RegisterAsync(string email, string password, string firstName, string lastName, CancellationToken ct = default)
    {
        if (await repository.GetByEmailAsync(email, ct) is not null)
            throw new DuplicateEmailException(email);

        var user = new User
        {
            Email = email,
            PasswordHash = passwordHasher.Hash(password),
            FirstName = firstName,
            LastName = lastName
        };

        var created = await repository.AddAsync(user, ct);
        var (token, expiresAt) = jwtService.GenerateToken(created);
        return new AuthTokenDto(token, expiresAt, UserDto.FromEntity(created));
    }

    public async Task<AuthTokenDto> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await repository.GetByEmailAsync(email, ct);
        if (user is null || !passwordHasher.Verify(password, user.PasswordHash))
            throw new InvalidCredentialsException();

        var (token, expiresAt) = jwtService.GenerateToken(user);
        return new AuthTokenDto(token, expiresAt, UserDto.FromEntity(user));
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await repository.GetAllAsync(ct);
        return users.Select(UserDto.FromEntity);
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("User", id);
        return UserDto.FromEntity(user);
    }

    public async Task<UserDto> UpdateAsync(Guid id, string? email, string? firstName, string? lastName, CancellationToken ct = default)
    {
        var user = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("User", id);

        if (email is not null) user.Email = email;
        if (firstName is not null) user.FirstName = firstName;
        if (lastName is not null) user.LastName = lastName;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        var updated = await repository.UpdateAsync(user, ct);
        return UserDto.FromEntity(updated);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("User", id);
        await repository.DeleteAsync(user, ct);
    }
}
