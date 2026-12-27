using System.IO;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft;
using CmlLib.Core.Auth.Microsoft.Sessions;
using XboxAuthNet.Game;
using XboxAuthNet.Game.Accounts;
using XboxAuthNet.Game.Msal;
using XboxAuthNet.Game.WindowsSecurity;

namespace ECLauncher.Services;

/// <summary>
/// Handles official Microsoft/Xbox/Minecraft Java authentication through the user's system browser.
/// Account tokens are stored in a DPAPI-protected file for the current Windows user.
/// </summary>
public sealed class MicrosoftAuthenticationService
{
    // Public application identifier from the Eternal Craft Microsoft app registration.
    private const string MicrosoftClientId = "8f5e1aab-4577-486b-b3de-368cc790538a";

    private readonly JELoginHandler _loginHandler;
    private readonly Task<Microsoft.Identity.Client.IPublicClientApplication> _msalApplication;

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

        _msalApplication = MsalClientHelper.BuildApplicationWithCache(MicrosoftClientId);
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
        var app = await _msalApplication.WaitAsync(cancellationToken);
        var authenticator = _loginHandler.CreateAuthenticatorWithNewAccount(cancellationToken);
        authenticator.AddMsalOAuth(app, msal => msal.SystemBrowser());
        authenticator.AddXboxAuthForJE(xbox => xbox.Full());
        authenticator.AddJEAuthenticator();
        return await authenticator.ExecuteForLauncherAsync();
    }

    public async Task<MSession> AuthenticateSilentlyAsync(
        JEGameAccount account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        var app = await _msalApplication.WaitAsync(cancellationToken);
        var authenticator = _loginHandler.CreateAuthenticator(account, cancellationToken);
        authenticator.AddMsalOAuth(app, msal => msal.Silent());
        authenticator.AddXboxAuthForJE(xbox => xbox.Full());
        authenticator.AddJEAuthenticator();
        return await authenticator.ExecuteForLauncherAsync();
    }

    public async Task SignOutAsync(
        JEGameAccount account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        var app = await _msalApplication.WaitAsync(cancellationToken);
        var authenticator = _loginHandler.CreateAuthenticator(account, cancellationToken);
        authenticator.AddMsalOAuth(app, msal => msal.ClearSession());
        authenticator.AddXboxAuthSignout();
        authenticator.AddJESignout();
        await authenticator.ExecuteForLauncherAsync();
    }
}
