using System.Text;

namespace GalagaNet9Shooter.Core;

/// <summary>
/// 화면 깜빡임을 방지하는 프론트/백 더블 버퍼입니다.
/// 논리 좌표 (x, y) 1칸을 콘솔 가로 2칸(HorizontalScale = 2)으로 렌더링합니다.
/// </summary>
public sealed class DoubleBuffer : IDisposable
{
    private readonly Cell[,] _front;
    private readonly Cell[,] _back;
    private readonly StringBuilder _sb = new();
    private bool _disposed;

    public int Width { get; }
    public int Height { get; }

    public DoubleBuffer(int width, int height)
    {
        Width = Math.Max(10, width);
        Height = Math.Max(10, height);
        _front = new Cell[Width, Height];
        _back = new Cell[Width, Height];

        AspectRatioConfig.ConfigureConsole(Width, Height);
        Invalidate();
    }

    public void Invalidate()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _front[x, y] = new Cell('\0', (ConsoleColor)(-1), (ConsoleColor)(-1));
            }
        }
    }

    public void Clear(char ch = ' ', ConsoleColor fg = ConsoleColor.Gray, ConsoleColor bg = ConsoleColor.Black)
    {
        char safe = ch == ' ' ? ' ' : EscapeHelper.SafeGlyph(ch);
        var cell = new Cell(safe, fg, bg);

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _back[x, y] = cell;
            }
        }
    }

    public void SetCell(int x, int y, char ch, ConsoleColor fg, ConsoleColor bg = ConsoleColor.Black)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;

        char safe = ch == ' ' ? ' ' : EscapeHelper.SafeGlyph(ch);
        _back[x, y] = new Cell(safe, fg, bg);
    }

    public void WriteText(int x, int y, string text, ConsoleColor fg, ConsoleColor bg = ConsoleColor.Black, bool escapeBackslash = true)
    {
        if (string.IsNullOrEmpty(text) || y < 0 || y >= Height)
            return;

        string rendered = escapeBackslash ? EscapeHelper.EscapeString(text) : text;
        int cx = x;
        for (int i = 0; i < rendered.Length; i++)
        {
            if (cx >= 0 && cx < Width)
            {
                SetCell(cx, y, rendered[i], fg, bg);
            }
            cx++;
        }
    }

    public void Present(int offsetX = 0, int offsetY = 0)
    {
        if (_disposed) return;

        int maxCol = Math.Max(1, Console.BufferWidth - 1);
        int maxRow = Math.Max(1, Console.BufferHeight - 1);

        for (int y = 0; y < Height; y++)
        {
            int drawRow = y + offsetY;
            if (drawRow < 0 || drawRow > maxRow)
                continue;

            int x = 0;
            while (x < Width)
            {
                int drawCol = (x + offsetX) * AspectRatioConfig.HorizontalScale;
                if (drawCol < 0 || drawCol >= maxCol)
                {
                    x++;
                    continue;
                }

                Cell next = _back[x, y];
                if (_front[x, y].Equals(next))
                {
                    x++;
                    continue;
                }

                int startX = x;
                ConsoleColor fg = next.Fg;
                ConsoleColor bg = next.Bg;
                _sb.Clear();

                while (x < Width)
                {
                    Cell cur = _back[x, y];
                    int curCol = (x + offsetX) * AspectRatioConfig.HorizontalScale;
                    if (_front[x, y].Equals(cur) || cur.Fg != fg || cur.Bg != bg || curCol < 0 || curCol >= maxCol)
                        break;

                    int seg = Math.Min(AspectRatioConfig.HorizontalScale, maxCol - curCol);
                    for (int s = 0; s < seg; s++)
                    {
                        _sb.Append(cur.Glyph);
                    }

                    _front[x, y] = cur;
                    x++;
                }

                int finalCol = Math.Clamp((startX + offsetX) * AspectRatioConfig.HorizontalScale, 0, maxCol - 1);
                Console.SetCursorPosition(finalCol, drawRow);
                Console.ForegroundColor = fg;
                Console.BackgroundColor = bg;
                Console.Write(_sb.ToString());
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Console.ResetColor();
    }

    private readonly record struct Cell(char Glyph, ConsoleColor Fg, ConsoleColor Bg);
}
