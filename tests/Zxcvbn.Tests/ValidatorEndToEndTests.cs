using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Zxcvbn.Tests;

// Drives the README ZxcvbnPasswordValidator sample end to end against a UserManager, proving
// the accept and reject paths and that it never throws. The sample's own test only constructs
// the validator; this exercises ValidateAsync.
public sealed class ValidatorEndToEndTests
{
    private sealed class AppUser
    {
        public string UserName { get; init; } = "tester";
    }

    private sealed class StubUserStore : IUserStore<AppUser>
    {
        public Task<string> GetUserIdAsync(AppUser user, CancellationToken cancellationToken) =>
            Task.FromResult("stub-id");

        public Task<string?> GetUserNameAsync(AppUser user, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(user.UserName);

        public Task SetUserNameAsync(AppUser user, string? userName, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<string?> GetNormalizedUserNameAsync(AppUser user, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(user.UserName?.ToUpperInvariant());

        public Task SetNormalizedUserNameAsync(AppUser user, string? normalizedName, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<IdentityResult> CreateAsync(AppUser user, CancellationToken cancellationToken) =>
            Task.FromResult(IdentityResult.Success);

        public Task<IdentityResult> UpdateAsync(AppUser user, CancellationToken cancellationToken) =>
            Task.FromResult(IdentityResult.Success);

        public Task<IdentityResult> DeleteAsync(AppUser user, CancellationToken cancellationToken) =>
            Task.FromResult(IdentityResult.Success);

        public Task<AppUser?> FindByIdAsync(string userId, CancellationToken cancellationToken) =>
            Task.FromResult<AppUser?>(null);

        public Task<AppUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken) =>
            Task.FromResult<AppUser?>(null);

        public void Dispose()
        {
        }
    }

    private static UserManager<AppUser> CreateUserManager() =>
        new(
            new StubUserStore(),
            optionsAccessor: null!,
            passwordHasher: null!,
            userValidators: System.Array.Empty<IUserValidator<AppUser>>(),
            passwordValidators: System.Array.Empty<IPasswordValidator<AppUser>>(),
            keyNormalizer: null!,
            errors: null!,
            services: null!,
            logger: null!);

    [Fact]
    public async Task Accepts_StrongPassword()
    {
        var validator = new ZxcvbnPasswordValidator<AppUser>(minimumScore: 3);
        using UserManager<AppUser> manager = CreateUserManager();
        var user = new AppUser();

        IdentityResult result = await validator.ValidateAsync(manager, user, "Tr0ub4dour&3");

        Assert.True(result.Succeeded);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Rejects_WeakPassword_WithFeedback()
    {
        var validator = new ZxcvbnPasswordValidator<AppUser>(minimumScore: 3);
        using UserManager<AppUser> manager = CreateUserManager();
        var user = new AppUser();

        IdentityResult result = await validator.ValidateAsync(manager, user, "password");

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == "PasswordTooWeak");
        Assert.All(result.Errors, e => Assert.False(string.IsNullOrWhiteSpace(e.Description)));
    }

    [Fact]
    public async Task Rejects_NullPassword()
    {
        var validator = new ZxcvbnPasswordValidator<AppUser>(minimumScore: 3);
        using UserManager<AppUser> manager = CreateUserManager();
        var user = new AppUser();

        IdentityResult result = await validator.ValidateAsync(manager, user, null);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == "PasswordRequired");
    }
}
