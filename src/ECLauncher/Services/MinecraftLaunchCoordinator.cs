using System.Diagnostics;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class MinecraftLaunchCoordinator(
    MinecraftLaunchService launchService,
    MinecraftProcessRunner processRunner)
{
    public async Task<Process> LaunchAsync(
        MinecraftLaunchRequest request,
        MinecraftExecutionSettings executionSettings,
        Action? minimizeLauncher = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(executionSettings);
        executionSettings.Validate();

        MinecraftLaunchRequest effectiveRequest = request with
        {
            MaximumRamMb = executionSettings.MaximumRamMb
        };

        Process preparedProcess = await launchService.PrepareGameProcessAsync(
            effectiveRequest, cancellationToken);
        try
        {
            Process startedProcess = processRunner.Start(preparedProcess);
            if (executionSettings.MinimizeOnGameStart && minimizeLauncher is not null)
            {
                try
                {
                    minimizeLauncher();
                }
                catch (Exception)
                {
                    // Minecraft is already running; a window-state failure must not report a failed launch.
                }
            }
            return startedProcess;
        }
        catch
        {
            preparedProcess.Dispose();
            throw;
        }
    }
}
