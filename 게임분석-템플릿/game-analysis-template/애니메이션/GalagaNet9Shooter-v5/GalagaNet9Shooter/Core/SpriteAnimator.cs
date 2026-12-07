namespace GalagaNet9Shooter.Core;

public sealed class SpriteFrame
{
    public string[] Lines { get; }
    public ConsoleColor Foreground { get; }
    public ConsoleColor Background { get; }

    public SpriteFrame(string[] lines, ConsoleColor foreground, ConsoleColor background = ConsoleColor.Black)
    {
        Lines = lines;
        Foreground = foreground;
        Background = background;
    }

    public int Width => Lines.Length > 0 ? Lines[0].Length : 1;
    public int Height => Lines.Length;
}

/// <summary>
/// 스프라이트 프레임 시퀀스를 델타 타임 기반으로 재생하는 애니메이션 컴포넌트입니다.
/// </summary>
public sealed class SpriteAnimator
{
    private readonly SpriteFrame[] _frames;
    private readonly double _frameDuration;
    private readonly bool _loop;
    private double _timer;
    private int _frameIndex;

    public bool IsFinished { get; private set; }

    public SpriteAnimator(SpriteFrame[] frames, double frameDuration, bool loop = true)
    {
        _frames = frames.Length > 0 ? frames : new[] { new SpriteFrame(new[] { "*" }, ConsoleColor.White) };
        _frameDuration = Math.Max(0.02, frameDuration);
        _loop = loop;
    }

    public SpriteFrame CurrentFrame => _frames[Math.Clamp(_frameIndex, 0, _frames.Length - 1)];

    public void Reset()
    {
        _timer = 0;
        _frameIndex = 0;
        IsFinished = false;
    }

    public void Update(double dt)
    {
        if (IsFinished) return;

        _timer += dt;
        while (_timer >= _frameDuration)
        {
            _timer -= _frameDuration;
            _frameIndex++;

            if (_frameIndex >= _frames.Length)
            {
                if (_loop)
                {
                    _frameIndex = 0;
                }
                else
                {
                    _frameIndex = _frames.Length - 1;
                    IsFinished = true;
                    break;
                }
            }
        }
    }

    public void Draw(DoubleBuffer buffer, double x, double y)
    {
        var frame = CurrentFrame;
        int startX = (int)Math.Round(x);
        int startY = (int)Math.Round(y);

        for (int r = 0; r < frame.Height; r++)
        {
            string row = frame.Lines[r];
            for (int c = 0; c < row.Length; c++)
            {
                char ch = row[c];
                if (ch == '.') continue;
                buffer.SetCell(startX + c, startY + r, ch, frame.Foreground, frame.Background);
            }
        }
    }
}
