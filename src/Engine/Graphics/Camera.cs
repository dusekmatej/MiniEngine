using System.Numerics;
using MiniEngine.Graphics.Presets;

namespace MiniEngine.Graphics;

public class Camera
{
    private float _zoom = 1f;

    public Vector3 Position { get; set; }

    public float Zoom
    {
        get => _zoom;
        set => _zoom = Math.Clamp(value, 0.1f, 5f);
    }

    public Vector2 ScreenOffset { get; set; }

    public IProjection Projection { get; set; }

    public Camera(Vector3 position)
        : this(position, new IsometricProjection(IsometricPreset.Default))
    {
    }

    public Camera(Vector3 position, IProjection projection)
    {
        ArgumentNullException.ThrowIfNull(projection);

        Position = position;
        Projection = projection;
    }

    public Vector2 WorldToScreen(Vector3 worldPosition)
    {
        Vector2 viewPosition = Projection.Project(worldPosition);
        Vector2 cameraPosition = new(Position.X, Position.Y);

        return (viewPosition - cameraPosition) * Zoom + ScreenOffset;
    }
}
