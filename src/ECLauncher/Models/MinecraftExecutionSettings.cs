namespace ECLauncher.Models;

public sealed record MinecraftExecutionSettings(
    int MaximumRamMb = 6656,
    bool MinimizeOnGameStart = true)
{
    public const int DefaultMaximumRamMb = 6656;
    public const int MinimumRamMb = 1024;
    public const int MaximumRamMbLimit = 12288;
    public const int RamStepMb = 512;

    public void Validate()
    {
        if (MaximumRamMb < MinimumRamMb ||
            MaximumRamMb > MaximumRamMbLimit ||
            MaximumRamMb % RamStepMb != 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaximumRamMb),
                "La memoria debe estar entre 1 GB y 12 GB, en pasos de 512 MB.");
        }
    }
}
