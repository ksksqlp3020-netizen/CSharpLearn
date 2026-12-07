using GalagaNet9Shooter.Core;
using GalagaNet9Shooter.Game;

namespace GalagaNet9Shooter.Scenes;

public sealed class TitleScene : IGameScene
{
    public string Id => "title";
    private readonly SceneManager _scenes;
    private readonly GameSessionData _data;
    private readonly SpriteAnimator _shipPreviewAnim;
    private readonly SpriteAnimator _bossPreviewAnim;
    private double _blinkTimer;

    public TitleScene(SceneManager scenes, GameSessionData data)
    {
        _scenes = scenes;
        _data = data;

        _shipPreviewAnim = new SpriteAnimator(new[]
        {
            new SpriteFrame(new[] { "..^..", "./|/.", "<|||>" }, ConsoleColor.Cyan),
            new SpriteFrame(new[] { "..^..", "./|/.", "<|!|>" }, ConsoleColor.White)
        }, 0.16, loop: true);

        _bossPreviewAnim = new SpriteAnimator(new[]
        {
            new SpriteFrame(new[] { "../VV/..", ".<[OO]>.", "(_/)/(_/" }, ConsoleColor.Yellow),
            new SpriteFrame(new[] { "../VV/..", ".<[oo]>.", "/_/)/_/" }, ConsoleColor.Red)
        }, 0.18, loop: true);
    }

    public void OnEnter()
    {
        _blinkTimer = 0;
    }

    public void Update(double dt, InputManager input)
    {
        _blinkTimer += dt;
        _shipPreviewAnim.Update(dt);
        _bossPreviewAnim.Update(dt);

        if (input.IsPressed(ConsoleKey.Enter) || input.IsPressed(ConsoleKey.Spacebar))
        {
            _data.ResetForRun();
            _scenes.SwitchTo("game");
        }
        else if (input.IsPressed(ConsoleKey.S))
        {
            _scenes.SwitchTo("shop");
        }
    }

    public void Render(DoubleBuffer buffer)
    {
        buffer.WriteText(8, 4, "=== GALAGA 5-PATTERN VERTICAL SHOOTER ===", ConsoleColor.Yellow);
        buffer.WriteText(10, 6, ".NET 9.0 | DoubleBuffer | 2x Aspect", ConsoleColor.DarkCyan);

        _bossPreviewAnim.Draw(buffer, 19, 9);
        _shipPreviewAnim.Draw(buffer, 20, 14);

        buffer.WriteText(5, 19, "5 Boss Patterns: Hover / Dive / Fan / Sweep / Rush", ConsoleColor.Gray);
        buffer.WriteText(5, 21, "Move: WASD / Arrows (Held) | Fire: Space / Z", ConsoleColor.White);
        buffer.WriteText(5, 23, "Shop: [S] | Escape Token: \\", ConsoleColor.Green);

        if (((int)(_blinkTimer * 2.5)) % 2 == 0)
        {
            buffer.WriteText(10, 27, "PRESS [ENTER] TO LAUNCH", ConsoleColor.Yellow);
        }
        buffer.WriteText(11, 29, "PRESS [ESC] TO EXIT", ConsoleColor.DarkGray);
    }
}
