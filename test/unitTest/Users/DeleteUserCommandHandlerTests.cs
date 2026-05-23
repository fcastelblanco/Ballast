using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Users;
using Domain.Entities;
using NSubstitute;

namespace unitTest.Users;

public class DeleteUserTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly UserService _sut;

    public DeleteUserTests()
        => _sut = new UserService(_repository, Substitute.For<IPasswordHasher>(), Substitute.For<IJwtService>());

    [Fact]
    public async Task DeleteAsync_ExistingUser_DeletesSuccessfully()
    {
        var id = Guid.NewGuid();
        var user = new User { Email = "a@b.com", PasswordHash = "h", FirstName = "A", LastName = "B" };
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(user);

        await _sut.DeleteAsync(id);

        await _repository.Received(1).DeleteAsync(user, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_UnknownId_ThrowsNotFoundException()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.DeleteAsync(Guid.NewGuid()));
    }
}
