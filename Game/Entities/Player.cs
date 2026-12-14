using System.Numerics;
using MiniEngine.Entities;
using MiniEngine.Components;
using MiniEngine.Game.Environment;

namespace MiniEngine.Game.Entities;

public class Player
{
    public Entity Entity { get; private set; }

    public Player(MainWorld world, Vector3 position)
{
    Entity = world.CreateEntity();

    world.Components.Add(Entity, new WorldTransformComponent()
    {
        Position = position,
        Rotation = 0f,
        Scale = Vector2.One
    });
}
}