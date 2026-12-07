using System.Text;

namespace GalagaNet9Shooter.Core;

/// <summary>
/// 이스케이프 문자를 명시적인 백슬래시(\) 표현으로 변환 및 정규화합니다.
/// </summary>
public static class EscapeHelper
{
    public const string BackslashToken = "\\";

    public static string EscapeString(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
            return string.Empty;

        var sb = new StringBuilder(raw.Length * 2);
        foreach (char c in raw)
        {
            switch (c)
            {
                case '\\':
                    sb.Append("\\\\");
                    break;
                case '\n':
                    sb.Append("\\n");
                    break;
                case '\r':
                    sb.Append("\\r");
                    break;
                case '\t':
                    sb.Append("\\t");
                    break;
                case '\0':
                    sb.Append("\\0");
                    break;
                default:
                    if (char.IsControl(c))
                    {
                        sb.Append("\\x");
                        sb.Append(((int)c).ToString("X2"));
                    }
                    else
                    {
                        sb.Append(c);
                    }
                    break;
            }
        }
        return sb.ToString();
    }

    public static char SafeGlyph(char c)
    {
        if (char.IsControl(c) || c == '\\')
            return '/';
        return c;
    }
}
