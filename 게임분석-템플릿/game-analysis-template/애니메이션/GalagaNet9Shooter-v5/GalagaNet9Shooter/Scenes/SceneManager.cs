using GalagaNet9Shooter.Core;

namespace GalagaNet9Shooter.Scenes;

public interface IGameScene
{
    string Id { get; }
    void OnEnter();
    void Update(double dt, InputManager input);
    void Render(DoubleBuffer buffer);
}

public sealed class SceneManager
{
    private readonly Dictionary<string, IGameScene> _scenes = new();
    public IGameScene? CurrentScene { get; private set; }
    public string CurrentSceneId => CurrentScene?.Id ?? string.Empty;
    public bool IsRunning { get; private set; } = true;

    public void Register(string id, IGameScene scene)
    {
        _scenes[id] = scene;
    }

    public void SwitchTo(string id)
    {
        if (_scenes.TryGetValue(id, out var next))
        {
            CurrentScene = next;
            CurrentScene.OnEnter();
        }
    }

    public void Update(double dt, InputManager input)
    {
        CurrentScene?.Update(dt, input);
    }

    public void Render(DoubleBuffer buffer)
    {
        CurrentScene?.Render(buffer);
    }

    public void Quit()
    {
        IsRunning = false;
    }
}

public sealed class GameSessionData
{
    public int Score { get; set; }
    public int Credits { get; set; } = 150;
    public int WaveReached { get; set; } = 1;
    public bool IsVictory { get; set; }

    public int WeaponLevel { get; set; } = 1;
    public int FireRateLevel { get; set; } = 1;
    public int HullLevel { get; set; } = 1;

    public double FireCooldownSeconds => Math.Max(0.09, 0.26 - (FireRateLevel - 1) * 0.035);
    public int MaxHull => 3 + (HullLevel - 1);

    public void ResetForRun()
    {
        Score = 0;
        WaveReached = 1;
        IsVictory = false;
    }
}
