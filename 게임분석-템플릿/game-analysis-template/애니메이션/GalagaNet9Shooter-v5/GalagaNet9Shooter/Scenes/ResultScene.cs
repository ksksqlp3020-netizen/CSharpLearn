using GalagaNet9Shooter.Core;

namespace GalagaNet9Shooter.Scenes;

public sealed class ResultScene : IGameScene
{
    public string Id => "result";
    private readonly SceneManager _scenes;
    private readonly GameSessionData _data;

    public ResultScene(SceneManager scenes, GameSessionData data)
    {
        _scenes = scenes;
        _data = data;
    }

    public void OnEnter() { }

    public void Update(double dt, InputManager input)
    {
        if (input.IsPressed(ConsoleKey.S))
        {
            _scenes.SwitchTo("shop");
        }
        else if (input.IsPressed(ConsoleKey.R) || input.IsPressed(ConsoleKey.Enter))
        {
            _data.ResetForRun();
            _scenes.SwitchTo("game");
        }
        else if (input.IsPressed(ConsoleKey.T))
        {
            _scenes.SwitchTo("title");
        }
    }

    public void Render(DoubleBuffer buffer)
    {
        string banner = _data.IsVictory ? "=== BOSS DEFEATED! ===" : "=== MISSION FAILED ===";
        ConsoleColor bannerColor = _data.IsVictory ? ConsoleColor.Yellow : ConsoleColor.Red;

        buffer.WriteText(9, 6, banner, bannerColor);
        buffer.WriteText(10, 10, $"Final Score : {_data.Score}", ConsoleColor.White);
        buffer.WriteText(10, 12, $"Credits     : {_data.Credits} CR", ConsoleColor.Green);
        buffer.WriteText(10, 14, $"Next Wave   : {_data.WaveReached}", ConsoleColor.Cyan);

        buffer.WriteText(7, 19, "[S] Enter Hangar Shop", ConsoleColor.Yellow);
        buffer.WriteText(7, 21, "[R / Enter] Retry Next Wave", ConsoleColor.White);
        buffer.WriteText(7, 23, "[T] Return to Title", ConsoleColor.Gray);
    }
}
