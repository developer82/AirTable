using AirTable.Application.Services;
using AirTable.Domain.Entities;
using AirTable.Interfaces.Persistence;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AEye.Tests.Application.Services;

/// <summary>Unit tests for <see cref="UserValidationService"/> credential validation.</summary>
public sealed class UserValidationServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();

    private UserValidationService CreateService()
    {
        return new UserValidationService(_userRepository.Object, NullLogger<UserValidationService>.Instance);
    }

    [Fact]
    public async Task ValidateCredentialsAsync_ValidCredentials_ReturnsUser()
    {
        var user = new User(1, "Ophir", "Ophir", "123456");
        _userRepository
            .Setup(repo => repo.GetByUsernameAsync("Ophir", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await CreateService().ValidateCredentialsAsync("Ophir", "123456");

        result.Should().BeSameAs(user);
    }

    [Fact]
    public async Task ValidateCredentialsAsync_WrongPassword_ReturnsNull()
    {
        var user = new User(1, "Ophir", "Ophir", "123456");
        _userRepository
            .Setup(repo => repo.GetByUsernameAsync("Ophir", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await CreateService().ValidateCredentialsAsync("Ophir", "wrong");

        result.Should().BeNull();
    }

    [Fact]
    public async Task ValidateCredentialsAsync_UnknownUser_ReturnsNull()
    {
        _userRepository
            .Setup(repo => repo.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await CreateService().ValidateCredentialsAsync("ghost", "123456");

        result.Should().BeNull();
    }

    [Theory]
    [InlineData("", "123456")]
    [InlineData("Ophir", "")]
    public async Task ValidateCredentialsAsync_MissingInput_ReturnsNullWithoutHittingRepository(string username, string password)
    {
        var result = await CreateService().ValidateCredentialsAsync(username, password);

        result.Should().BeNull();
        _userRepository.Verify(
            repo => repo.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
