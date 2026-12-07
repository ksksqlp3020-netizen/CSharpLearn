namespace GalagaNet9Shooter.Core;

/// <summary>
/// 입력을 '누르고 있을 때(Held)', '이번 프레임에 눌렀을 때(Pressed)', '이번 프레임에 뗐을 때(Released)'로 구분합니다.
/// </summary>
public sealed class InputManager
{
    private readonly HashSet<ConsoleKey> _currentHeld = new();
    private readonly HashSet<ConsoleKey> _previousHeld = new();
    private readonly HashSet<ConsoleKey> _pressedThisFrame = new();
    private readonly HashSet<ConsoleKey> _releasedThisFrame = new();
    private readonly Dictionary<ConsoleKey, int> _keyGraceFrames = new();

    public void Poll()
    {
        _pressedThisFrame.Clear();
        _releasedThisFrame.Clear();

        var seenKeys = new HashSet<ConsoleKey>();
        while (Console.KeyAvailable)
        {
            var key = Console.ReadKey(intercept: true).Key;
            seenKeys.Add(key);
            _keyGraceFrames[key] = 4;
        }

        var nextHeld = new HashSet<ConsoleKey>();

        foreach (var kv in _keyGraceFrames.ToList())
        {
            if (!seenKeys.Contains(kv.Key))
            {
                int rem = kv.Value - 1;
                if (rem <= 0)
                    _keyGraceFrames.Remove(kv.Key);
                else
                    _keyGraceFrames[kv.Key] = rem;
            }
        }

        foreach (var k in _keyGraceFrames.Keys)
        {
            nextHeld.Add(k);
        }

        foreach (var key in nextHeld)
        {
            if (!_previousHeld.Contains(key))
            {
                _pressedThisFrame.Add(key);
            }
        }

        foreach (var key in _previousHeld)
        {
            if (!nextHeld.Contains(key))
            {
                _releasedThisFrame.Add(key);
            }
        }

        _currentHeld.Clear();
        foreach (var k in nextHeld)
            _currentHeld.Add(k);

        _previousHeld.Clear();
        foreach (var k in _currentHeld)
            _previousHeld.Add(k);
    }

    public bool IsHeld(ConsoleKey key) => _currentHeld.Contains(key);
    public bool IsPressed(ConsoleKey key) => _pressedThisFrame.Contains(key);
    public bool IsReleased(ConsoleKey key) => _releasedThisFrame.Contains(key);
}
