using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using Domain.Entities;
using NSubstitute;

namespace unitTest.Users;

public class UpdateUserTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly UserService _sut;

    public UpdateUserTests()
        => _sut = new UserService(_repository, Substitute.For<IPasswordHasher>(), Substitute.For<IJwtService>());

    [Fact]
    public async Task UpdateAsync_ExistingUser_UpdatesAndReturnsDto()
    {
        var id = Guid.NewGuid();
        var user = new User { Email = "old@b.com", PasswordHash = "h", FirstName = "Old", LastName = "Name" };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(user);
        _repository.UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(c => c.Arg<User>());

        var result = await _sut.UpdateAsync(id, "new@b.com", "New", null);

        Assert.Equal("new@b.com", result.Email);
        Assert.Equal("New", result.FirstName);
        Assert.Equal("Name", result.LastName);
    }

    [Fact]
    public async Task UpdateAsync_UnknownId_ThrowsNotFoundException()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.UpdateAsync(Guid.NewGuid(), null, null, null));
    }

    [Fact]
    public async Task UpdateAsync_NullFields_DoesNotOverwriteExistingValues()
    {
        var id = Guid.NewGuid();
        var user = new User { Email = "a@b.com", PasswordHash = "h", FirstName = "Keep", LastName = "This" };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(user);
        _repository.UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(c => c.Arg<User>());

        var result = await _sut.UpdateAsync(id, null, null, null);

        Assert.Equal("a@b.com", result.Email);
        Assert.Equal("Keep", result.FirstName);
        Assert.Equal("This", result.LastName);
    }
}
