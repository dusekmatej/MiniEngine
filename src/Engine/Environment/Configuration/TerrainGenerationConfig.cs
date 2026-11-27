namespace MiniEngine.Environment.Configurations;

public sealed class TerrainGenerationConfig
{
    public PlainsConfig Plains { get; } = new();
    public MountainConfig Mountains { get; } = new();
}