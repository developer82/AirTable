using AEye.Tests.Infrastructure.TestSupport;
using FluentAssertions;

namespace AEye.Tests.Infrastructure.Persistence;

/// <summary>Integration tests for <see cref="AirTable.Infrastructure.Persistence.UserRepository"/> against SQLite.</summary>
public sealed class UserRepositoryTests
{
    [Fact]
    public async Task GetByUsernameAsync_ReturnsSeededUser()
    {
        using var db = new SqliteTestDatabase();
        await db.Initializer.InitializeAsync();
        var repository = db.CreateUserRepository();

        var user = await repository.GetByUsernameAsync("Ophir");

        user.Should().NotBeNull();
        user!.Name.Should().Be("Ophir");
        user.Username.Should().Be("Ophir");
        user.Password.Should().Be("123456");
    }

    [Fact]
    public async Task GetByUsernameAsync_UnknownUser_ReturnsNull()
    {
        using var db = new SqliteTestDatabase();
        await db.Initializer.InitializeAsync();
        var repository = db.CreateUserRepository();

        var user = await repository.GetByUsernameAsync("nobody");

        user.Should().BeNull();
    }

    [Fact]
    public async Task InitializeAsync_RunTwice_DoesNotDuplicateSeedUser()
    {
        using var db = new SqliteTestDatabase();
        await db.Initializer.InitializeAsync();
        await db.Initializer.InitializeAsync();
        var repository = db.CreateUserRepository();

        var user = await repository.GetByUsernameAsync("Ophir");

        user.Should().NotBeNull();
    }
}
