namespace ECLauncher.Models;

/// <summary>
/// Loader metadata for one server's required Minecraft installation.
/// This describes a profile; it does not install the loader.
/// </summary>
public enum MinecraftLoader
{
    Vanilla,
    Forge,
    Fabric,
    NeoForge
}

/// <summary>
/// Exact game/loader profile assigned to a server by trusted launcher configuration.
/// Null means the server is not ready to launch.
/// </summary>
public sealed record ServerLaunchProfile(
    string MinecraftVersion,
    MinecraftLoader Loader,
    string? LoaderVersion,
    string InstalledProfileId);
