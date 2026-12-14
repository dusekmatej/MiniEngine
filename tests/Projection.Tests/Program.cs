using System.Numerics;
using MiniEngine.Graphics;
using MiniEngine.Graphics.Presets;

var preset = IsometricPreset.Default;

{
    var camera = new Camera(new Vector3(0f, -1.125f, 0f));

    foreach (float zoom in new[] { 0.1f, 0.5f, 1f, 1.1f, 2.357f, 5f })
    {
        camera.Zoom = zoom;

        for (int worldX = -20; worldX <= 20; worldX++)
        {
            for (int worldY = -20; worldY <= 20; worldY++)
            {
                Vector2 expected = PreviousChunkFormula(worldX, worldY, preset, camera);
                Vector2 actual = camera.WorldToScreen(new Vector3(worldX, worldY, 0f));

                Check(actual == expected, $"Chunk tile {worldX},{worldY} at zoom {zoom} should stay where it was drawn before.");
            }
        }
    }
}

{
    var camera = new Camera(Vector3.Zero, new IsometricProjection(preset))
    {
        ScreenOffset = new Vector2(-0.15f, 0.35f)
    };

    for (int gridX = 0; gridX < 9; gridX++)
    {
        for (int gridY = 0; gridY < 9; gridY++)
        {
            Vector2 expected = PreviousPlatformFormula(gridX, gridY, preset);
            Vector2 actual = camera.WorldToScreen(new Vector3(gridX, gridY, 0f));

            Check(actual == expected, $"Platform tile {gridX},{gridY} should stay where it was drawn before.");
        }
    }
}

{
    var camera = new Camera(Vector3.Zero) { Zoom = 2f };
    var worldPosition = new Vector3(3f, 1f, 0f);

    Vector2 before = camera.WorldToScreen(worldPosition);
    camera.Position += new Vector3(0.25f, -0.5f, 0f);
    Vector2 after = camera.WorldToScreen(worldPosition);

    CheckClose(after - before, new Vector2(-0.5f, 1f), "Moving the camera should move the picture the other way, scaled by zoom.");
}

{
    var camera = new Camera(new Vector3(0.1f, 0.2f, 0f)) { ScreenOffset = new Vector2(0.3f, -0.4f) };
    var worldPosition = new Vector3(4f, -2f, 0f);

    Vector2 atZoomOne = camera.WorldToScreen(worldPosition) - camera.ScreenOffset;
    camera.Zoom = 3f;
    Vector2 atZoomThree = camera.WorldToScreen(worldPosition) - camera.ScreenOffset;

    CheckClose(atZoomThree, atZoomOne * 3f, "Zoom should scale the distance from the camera.");
}

{
    var camera = new Camera(Vector3.Zero);
    var worldPosition = new Vector3(2f, 5f, 0f);

    Vector2 withoutOffset = camera.WorldToScreen(worldPosition);
    camera.ScreenOffset = new Vector2(0.5f, -0.25f);
    camera.Zoom = 4f;
    Vector2 withOffset = camera.WorldToScreen(worldPosition);

    CheckClose(withOffset - withoutOffset * 4f, new Vector2(0.5f, -0.25f), "The screen offset should not be scaled by zoom.");
}

{
    var camera = new Camera(Vector3.Zero) { Zoom = 2f };

    Vector2 ground = camera.WorldToScreen(new Vector3(1f, 1f, 0f));
    Vector2 raised = camera.WorldToScreen(new Vector3(1f, 1f, 2f));

    CheckClose(raised - ground, new Vector2(0f, 2f * preset.ElevationStep * 2f), "Height should lift the point up by ElevationStep per level.");
}

{
    var camera = new Camera(Vector3.Zero);
    Vector2 origin = camera.WorldToScreen(Vector3.Zero);

    Check(camera.WorldToScreen(Vector3.UnitX).X > origin.X && camera.WorldToScreen(Vector3.UnitX).Y < origin.Y,
        "World X should go right and down.");
    Check(camera.WorldToScreen(Vector3.UnitY).X < origin.X && camera.WorldToScreen(Vector3.UnitY).Y < origin.Y,
        "World Y should go left and down.");
}

{
    var camera = new Camera(new Vector3(1f, 2f, 0f), new FlatProjection(0.1f)) { Zoom = 2f };

    CheckClose(camera.WorldToScreen(new Vector3(3f, 4f, 7f)), new Vector2(-1.4f, -3.2f),
        "Another projection should get camera position and zoom without changes to the camera.");

    camera.Projection = new IsometricProjection(preset);
    Check(camera.Projection is IsometricProjection, "The projection should be replaceable at runtime.");
}

{
    var camera = new Camera(Vector3.Zero);

    Check(camera.Projection is IsometricProjection { Preset: var defaultPreset } && defaultPreset == IsometricPreset.Default,
        "A camera should use the default isometric view when no projection is given.");
    ExpectException<ArgumentNullException>(() => new Camera(Vector3.Zero, null!));
}

Console.WriteLine("Projection checks passed.");

static Vector2 PreviousChunkFormula(int worldX, int worldY, IsometricPreset preset, Camera camera)
{
    float projectedX = (worldX - worldY) * preset.FootprintWidth / 2f;
    float projectedY = -(worldX + worldY) * preset.FootprintHeight / 2f;

    return (new Vector2(projectedX, projectedY) - new Vector2(camera.Position.X, camera.Position.Y)) * camera.Zoom;
}

static Vector2 PreviousPlatformFormula(int gridX, int gridY, IsometricPreset preset)
{
    float screenX = -0.15f + (gridX - gridY) * preset.FootprintWidth / 2f;
    float screenY = 0.35f - (gridX + gridY) * preset.FootprintHeight / 2f;

    return new Vector2(screenX, screenY);
}

static void Check(bool condition, string message)
{
    if (!condition)
        throw new Exception(message);
}

static void CheckClose(Vector2 actual, Vector2 expected, string message)
{
    if (Vector2.Distance(actual, expected) > 0.0001f)
        throw new Exception($"{message} Expected {expected}, got {actual}.");
}

static void ExpectException<TException>(Action action) where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new Exception($"Expected {typeof(TException).Name}.");
}

sealed class FlatProjection(float tileSize) : IProjection
{
    public Vector2 Project(Vector3 worldPosition)
        => new(worldPosition.X * tileSize, worldPosition.Y * tileSize);
}
