using System.Text.RegularExpressions;
using CmlLib.Core.Auth;

namespace ECLauncher.Services;

/// <summary>
/// Creates a temporary local Minecraft session. It does not authenticate with Microsoft
/// and must not be used to access servers that require official authentication.
/// </summary>
public sealed class OfflineSessionService
{
    private static readonly Regex UsernamePattern = new(
        "^[A-Za-z0-9_]{3,16}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public MSession CreateSession(string username)
    {
        string normalizedUsername = username?.Trim() ?? string.Empty;
        if (!UsernamePattern.IsMatch(normalizedUsername))
        {
            throw new ArgumentException(
                "El nombre debe tener entre 3 y 16 caracteres y usar solo letras sin acentos, números o guion bajo.",
                nameof(username));
        }

        return MSession.CreateOfflineSession(normalizedUsername);
    }
}
