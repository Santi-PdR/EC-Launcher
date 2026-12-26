using Microsoft.Web.WebView2.Core;

namespace ECLauncher.Services;

public sealed record WebView2RuntimeStatus(
    bool IsAvailable,
    string? Version,
    string? Error);

/// <summary>
/// Checks whether the Evergreen WebView2 Runtime is available for Microsoft OAuth.
/// Does not download or install software.
/// </summary>
public sealed class WebView2RuntimeService
{
    public WebView2RuntimeStatus Check()
    {
        try
        {
            string version = CoreWebView2Environment.GetAvailableBrowserVersionString();
            return new WebView2RuntimeStatus(
                !string.IsNullOrWhiteSpace(version),
                version,
                null);
        }
        catch (WebView2RuntimeNotFoundException exception)
        {
            return new WebView2RuntimeStatus(false, null, exception.Message);
        }
        catch (Exception exception)
        {
            return new WebView2RuntimeStatus(false, null, exception.Message);
        }
    }
}
