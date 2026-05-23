namespace Application.Users;

public record AuthTokenDto(string Token, DateTimeOffset ExpiresAt, UserDto User);
