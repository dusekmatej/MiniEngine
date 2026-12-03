using System.ComponentModel;
using System.Numerics;

namespace MiniEngine.Components;

public struct WorldTransformComponent : IComponent
{
    public float Rotation;
    public Vector2 Scale;
    public Vector3 Position;

    public ISite? Site { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public event EventHandler? Disposed;

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
