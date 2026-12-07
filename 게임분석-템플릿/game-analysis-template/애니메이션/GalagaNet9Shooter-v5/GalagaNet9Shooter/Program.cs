using GalagaNet9Shooter.Core;
using GalagaNet9Shooter.Scenes;

namespace GalagaNet9Shooter;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = false;

        // 논리 캔버스: 가로 44, 세로 38 (가로 2배 비율 보정으로 실제 콘솔 가로 버퍼 88칸 사용)
        const int logicalWidth = 44;
        const int logicalHeight = 38;

        using var buffer = new DoubleBuffer(logicalWidth, logicalHeight);
        var input = new InputManager();
        var gameData = new GameSessionData();
        var scenes = new SceneManager();

        scenes.Register("title", new TitleScene(scenes, gameData));
        scenes.Register("game", new GameScene(scenes, gameData));
        scenes.Register("result", new ResultScene(scenes, gameData));
        scenes.Register("shop", new ShopScene(scenes, gameData));

        scenes.SwitchTo("title");

        long lastTicks = System.Diagnostics.Stopwatch.GetTimestamp();
        double tickFreq = System.Diagnostics.Stopwatch.Frequency;

        while (scenes.IsRunning)
        {
            long nowTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            double deltaTime = Math.Clamp((nowTicks - lastTicks) / tickFreq, 0.0, 0.05);
            lastTicks = nowTicks;

            input.Poll();
            if (input.IsPressed(ConsoleKey.Escape) && scenes.CurrentSceneId == "title")
            {
                scenes.Quit();
                break;
            }

            scenes.Update(deltaTime, input);

            buffer.Clear(' ', ConsoleColor.Gray, ConsoleColor.Black);
            scenes.Render(buffer);
            buffer.Present();

            int sleepMs = Math.Max(1, 16 - (int)(deltaTime * 1000.0));
            Thread.Sleep(sleepMs);
        }

        Console.CursorVisible = true;
        Console.ResetColor();
        Console.Clear();
    }
}
