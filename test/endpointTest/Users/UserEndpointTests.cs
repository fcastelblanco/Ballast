using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Users;

namespace endpointTest.Users;

public class UserEndpointTests(App app) : IClassFixture<App>
{
    private HttpClient Anon() => app.CreateClient();

    private HttpClient Auth()
    {
        var client = app.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", app.AuthToken);
        return client;
    }

    // --- Auth endpoints ---

    [Fact]
    public async Task Register_NewUser_ReturnsTokenAndUser()
    {
        var rsp = await Anon().PostAsJsonAsync("/auth/register", new
        {
            email = $"{Guid.NewGuid():N}@test.com",
            password = "Pass@1234",
            firstName = "New",
            lastName = "User"
        });

        rsp.EnsureSuccessStatusCode();
        var body = await rsp.Content.ReadFromJsonAsync<AuthTokenDto>();
        Assert.NotNull(body);
        Assert.NotEmpty(body.Token);
        Assert.NotEqual(Guid.Empty, body.User.Id);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns400()
    {
        var rsp = await Anon().PostAsJsonAsync("/auth/register", new
        {
            email = "testuser@ballast.com",
            password = "Pass@1234",
            firstName = "Dup",
            lastName = "User"
        });

        Assert.Equal(HttpStatusCode.BadRequest, rsp.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var rsp = await Anon().PostAsJsonAsync("/auth/login", new
        {
            email = "testuser@ballast.com",
            password = "Test@1234"
        });

        rsp.EnsureSuccessStatusCode();
        var body = await rsp.Content.ReadFromJsonAsync<AuthTokenDto>();
        Assert.NotNull(body?.Token);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var rsp = await Anon().PostAsJsonAsync("/auth/login", new
        {
            email = "testuser@ballast.com",
            password = "wrong"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, rsp.StatusCode);
    }

    // --- Protected endpoints ---

    [Fact]
    public async Task GetUsers_WithoutToken_Returns401()
    {
        var rsp = await Anon().GetAsync("/users");
        Assert.Equal(HttpStatusCode.Unauthorized, rsp.StatusCode);
    }

    [Fact]
    public async Task GetUsers_WithToken_ReturnsUsers()
    {
        var rsp = await Auth().GetAsync("/users");
        rsp.EnsureSuccessStatusCode();
        var users = await rsp.Content.ReadFromJsonAsync<IEnumerable<UserDto>>();
        Assert.NotNull(users);
        Assert.NotEmpty(users);
    }

    [Fact]
    public async Task GetUserById_WithToken_ReturnsUser()
    {
        var rsp = await Auth().GetAsync($"/users/{app.TestUserId}");
        rsp.EnsureSuccessStatusCode();
        var user = await rsp.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal(app.TestUserId, user!.Id);
    }

    [Fact]
    public async Task GetUserById_UnknownId_Returns404()
    {
        var rsp = await Auth().GetAsync($"/users/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, rsp.StatusCode);
    }

    [Fact]
    public async Task UpdateUser_WithToken_ReturnsUpdatedUser()
    {
        var rsp = await Auth().PutAsJsonAsync($"/users/{app.TestUserId}", new
        {
            firstName = "Updated",
            lastName = "Name"
        });

        rsp.EnsureSuccessStatusCode();
        var user = await rsp.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal("Updated", user!.FirstName);
        Assert.Equal("Name", user.LastName);
    }

    [Fact]
    public async Task DeleteUser_WithToken_Returns204()
    {
        // Create a disposable user first
        var register = await Anon().PostAsJsonAsync("/auth/register", new
        {
            email = $"{Guid.NewGuid():N}@delete.com",
            password = "Pass@1234",
            firstName = "Del",
            lastName = "Me"
        });
        var created = await register.Content.ReadFromJsonAsync<AuthTokenDto>();

        var rsp = await Auth().DeleteAsync($"/users/{created!.User.Id}");
        Assert.Equal(HttpStatusCode.NoContent, rsp.StatusCode);
    }
}
