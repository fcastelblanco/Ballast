using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using Domain.Entities;
using NSubstitute;

namespace unitTest.Users;

public class GetUserByIdTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly UserService _sut;

    public GetUserByIdTests()
        => _sut = new UserService(_repository, Substitute.For<IPasswordHasher>(), Substitute.For<IJwtService>());

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsUserDto()
    {
        var id = Guid.NewGuid();
        var user = new User { Email = "a@b.com", PasswordHash = "h", FirstName = "A", LastName = "B" };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(user);

        var result = await _sut.GetByIdAsync(id);

        Assert.Equal("a@b.com", result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ThrowsNotFoundException()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.GetByIdAsync(Guid.NewGuid()));
    }
}
