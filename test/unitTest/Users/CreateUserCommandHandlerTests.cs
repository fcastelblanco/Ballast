using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using Domain.Entities;
using NSubstitute;

namespace unitTest.Users;

public class RegisterTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtService _jwt = Substitute.For<IJwtService>();
    private readonly UserService _sut;

    public RegisterTests()
    {
        _hasher.Hash(Arg.Any<string>()).Returns("hashed");
        _jwt.GenerateToken(Arg.Any<User>()).Returns(("token", DateTimeOffset.UtcNow.AddHours(1)));
        _sut = new UserService(_repository, _hasher, _jwt);
    }

    [Fact]
    public async Task RegisterAsync_NewEmail_CreatesUserAndReturnsToken()
    {
        _repository.GetByEmailAsync("a@b.com", Arg.Any<CancellationToken>()).Returns((User?)null);
        _repository.AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(c => c.Arg<User>());

        var result = await _sut.RegisterAsync("a@b.com", "pass", "John", "Doe");

        Assert.Equal("token", result.Token);
        Assert.Equal("a@b.com", result.User.Email);
        Assert.Equal("John", result.User.FirstName);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsDuplicateEmailException()
    {
        var existing = new User { Email = "a@b.com", PasswordHash = "h", FirstName = "A", LastName = "B" };
        _repository.GetByEmailAsync("a@b.com", Arg.Any<CancellationToken>()).Returns(existing);

        await Assert.ThrowsAsync<DuplicateEmailException>(() =>
            _sut.RegisterAsync("a@b.com", "pass", "A", "B"));
    }

    [Fact]
    public async Task RegisterAsync_HashesPasswordBeforeSaving()
    {
        _repository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((User?)null);
        _repository.AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(c => c.Arg<User>());

        await _sut.RegisterAsync("a@b.com", "plaintext", "A", "B");

        _hasher.Received(1).Hash("plaintext");
    }
}
