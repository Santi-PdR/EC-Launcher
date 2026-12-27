using System.ComponentModel;
using System.Diagnostics;

namespace ECLauncher.Services;

public sealed class MinecraftProcessRunner
{
    public Process Start(Process preparedProcess)
    {
        ArgumentNullException.ThrowIfNull(preparedProcess);
        if (string.IsNullOrWhiteSpace(preparedProcess.StartInfo.FileName))
            throw new LaunchBlockedException("No se preparó una ruta válida para iniciar Minecraft.");

        try
        {
            if (!preparedProcess.Start())
                throw new LaunchBlockedException("Windows no pudo iniciar el proceso de Minecraft.");
            return preparedProcess;
        }
        catch (LaunchBlockedException)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is InvalidOperationException or Win32Exception or UnauthorizedAccessException or ArgumentException)
        {
            throw new LaunchBlockedException($"No se pudo iniciar Minecraft. {exception.Message}");
        }
    }
}
