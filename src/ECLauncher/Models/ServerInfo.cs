namespace ECLauncher.Models;

public sealed record ServerInfo(
    string Id,
    string Name,
    string Description,
    string Host,
    ushort Port,
    bool IsSecret = false);
