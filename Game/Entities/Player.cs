using System.Numerics;
using MiniEngine.Entities;
using MiniEngine.Components;
using MiniEngine.Game.Environment;

namespace MiniEngine.Game.Entities;

public class Player
{
    public Entity Entity { get; private set; }

    public Player(MainWorld world)
    {
        Entity = world.CreateEntity();

        world.Components.Add(Entity, new WorldTransformComponent()
        {
            Position = Vector3.Zero,
            Rotation = 0f,
            Scale = Vector2.One
        });
    }
}