using System.Numerics;
using MiniEngine.Graphics.Presets;

namespace MiniEngine.Graphics;

public class IsometricProjection : IProjection
{
    public IsometricPreset Preset { get; }

    public IsometricProjection(IsometricPreset preset)
    {
        Preset = preset;
    }

    public Vector2 Project(Vector3 worldPosition)
    {
        float viewX = (worldPosition.X - worldPosition.Y) * Preset.FootprintWidth / 2f;
        float viewY = -(worldPosition.X + worldPosition.Y) * Preset.FootprintHeight / 2f;

        viewY += worldPosition.Z * Preset.ElevationStep;

        return new Vector2(viewX, viewY);
    }
}
