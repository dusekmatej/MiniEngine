using System.Numerics;

namespace MiniEngine.Graphics;

public interface IProjection
{
    Vector2 Project(Vector3 worldPosition);
}
