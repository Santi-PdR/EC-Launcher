using System.IO;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft;
using CmlLib.Core.Auth.Microsoft.Sessions;
using XboxAuthNet.Game;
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

    public JEGameAccount? GetMostRecentAccount() =>
        GetAccounts()
            .OrderByDescending(account => account.LastAccess)
            .FirstOrDefault();

    public async Task<MSession> AuthenticateInteractivelyAsync(
        CancellationToken cancellationToken = default)
    {
        var authenticator = _loginHandler.CreateAuthenticatorWithNewAccount(cancellationToken);
        authenticator.AddMicrosoftOAuthForJE(oauth => oauth.Interactive());
        authenticator.AddXboxAuthForJE(xbox => xbox.Full());
        authenticator.AddJEAuthenticator();
        return await authenticator.ExecuteForLauncherAsync();
    }

    public async Task<MSession> AuthenticateSilentlyAsync(
        JEGameAccount account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        var authenticator = _loginHandler.CreateAuthenticator(account, cancellationToken);
        authenticator.AddMicrosoftOAuthForJE(oauth => oauth.Silent());
        authenticator.AddXboxAuthForJE(xbox => xbox.Full());
        authenticator.AddJEAuthenticator();
        return await authenticator.ExecuteForLauncherAsync();
    }

    public Task SignOutAsync(
        JEGameAccount account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        return _loginHandler.Signout(account, cancellationToken);
    }
}
