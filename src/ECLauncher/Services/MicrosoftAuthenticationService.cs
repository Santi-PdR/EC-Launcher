using System.IO;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft;
using CmlLib.Core.Auth.Microsoft.Sessions;
using XboxAuthNet.Game.Accounts;
using XboxAuthNet.Game.WindowsSecurity;

namespace ECLauncher.Services;

/// <summary>
/// Handles official Microsoft/Xbox/Minecraft Java authentication.
/// Account tokens are stored in a DPAPI-protected file for the current Windows user.
/// </summary>
public sealed class MicrosoftAuthenticationService
{
    private readonly JELoginHandler _loginHandler;

    public MicrosoftAuthenticationService()
    {
        string accountDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EternalCraft");
        Directory.CreateDirectory(accountDirectory);

        string protectedAccountsPath = Path.Combine(accountDirectory, "accounts.bin");
        var protectedStorage = new ProtectedJsonFileStorage(protectedAccountsPath);
        var accountManager = new JsonXboxGameAccountManager(
            protectedStorage,
            JEGameAccount.FromSessionStorage,
            null);

        _loginHandler = new JELoginHandlerBuilder()
            .WithAccountManager(accountManager)
            .Build();
    }

    public IReadOnlyList<JEGameAccount> GetAccounts() =>
        _loginHandler.AccountManager.GetAccounts()
            .OfType<JEGameAccount>()
            .ToList();

    public Task<MSession> AuthenticateAsync(CancellationToken cancellationToken = default) =>
        _loginHandler.Authenticate(cancellationToken);

    public Task<MSession> AuthenticateInteractivelyAsync(CancellationToken cancellationToken = default) =>
        _loginHandler.AuthenticateInteractively(cancellationToken);

    public Task<MSession> AuthenticateSilentlyAsync(
        JEGameAccount account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        return _loginHandler.AuthenticateSilently(account, cancellationToken);
    }

    public Task SignOutAsync(
        JEGameAccount account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        return _loginHandler.Signout(account, cancellationToken);
    }
}
