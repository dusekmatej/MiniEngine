using MiniEngine.Graphics.Presets;
using MiniEngine.Graphics.Fonts;
using MiniEngine.Graphics;
using MiniEngine.Core;
using MiniEngine.Game.Rendering;
using MiniEngine.Game.Environment;
using System.Numerics;
using MiniEngine.Input;
using EngineKey = MiniEngine.Input.Key;
using MiniEngine.Entities;
using MiniEngine.Components;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;
using MiniEngine.Game.Entities;
using MiniEngine.Environment;

namespace MiniEngine.Game;

public class Game : IGame
{
    private Graphics2D? _drawing;
    private FontManager? _fontManager;
    private FontAssetHandle? _debugFont;

    private TextureAssetHandle? _tileTexture;
    private TextureAssets? _textureAssets;

    private IsometricPreset _preset = IsometricPreset.Default;

    private readonly MainScene _mainScene = new();
    private readonly Camera _camera = new(new Vector3(0f, -1.125f, 0f));
    private KeyboardInput? _keyboard;
    private MouseInput? _mouse;
    private Player _player;
    private const float PlayerSpeed = 2f;

    public Game()
        => _preset = IsometricPreset.Default;

    public void Initialize(
        Graphics2D graphics,
        TextureAssets textureAssets,
        FontManager fontManager,
        KeyboardInput keyboard,
        MouseInput mouse)
    {
        _textureAssets = textureAssets;
        _drawing = graphics;
        _fontManager = fontManager;
        _keyboard = keyboard;
        _mouse = mouse;
        
        _player = new Player(_mainScene.MainWorld, Vector3.Zero);
                   
        Console.WriteLine("Game: Initializing game...");

        _tileTexture = textureAssets.Load("Terrain/Grass/tile_040");
        
        InitializeFont();
    }

    public void Update(float deltaTime)
    {
        
        if (_keyboard is null)
        return;

        ref var transform = ref _mainScene.MainWorld.Components.Get<WorldTransformComponent>(_player.Entity);


        if (_mouse is not null)
        {
            Vector2 scroll = _mouse.ConsumeScroll();

         if (scroll.Y != 0)
         {
             _camera.Zoom *= MathF.Pow(1.1f, scroll.Y);
         }
        }

    Vector3 movement = Vector3.Zero;

        if (_keyboard.IsKeyDown(EngineKey.W))
            movement.Y += 1f;

        if (_keyboard.IsKeyDown(EngineKey.S))
            movement.Y -= 1f;

        if (_keyboard.IsKeyDown(EngineKey.A))
            movement.X -= 1f;

        if (_keyboard.IsKeyDown(EngineKey.D))
            movement.X += 1f;

        if (movement != Vector3.Zero)
        {
            movement = Vector3.Normalize(movement);
            
            transform.Position += movement * PlayerSpeed * deltaTime;
        }
        
    }

    public void Render()
    {
        var world = _mainScene.MainWorld;

        if (_drawing is null || _debugFont is null)
            throw new Exception("Game: Drawing or debug font is not initialized.");

        // Drawing.DrawPremadeItems(_drawing, _debugFont, _tileTexture);

        DrawPlatformDto _drawPlatformDto = new DrawPlatformDto(
            _drawing,
            _tileTexture,
            MainWorld.GridSize,
            _preset,
            world.Map
        );

            Drawing.DrawChunk(_drawing, _textureAssets, world.Chunk, world.TileDefinitions, _preset, _camera);

            ref var transform = ref world.Components.Get<WorldTransformComponent>(_player.Entity);

            Drawing.DrawPlayer(_drawing,transform.Position,_camera);
    }

    private void InitializeFont()
    {
        string fontPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "Fonts",
            "JetBrainsMono-Bold.ttf"
        );

        _debugFont = _fontManager.AddFont(
            "debug",
            fontPath
        );
    }
}
