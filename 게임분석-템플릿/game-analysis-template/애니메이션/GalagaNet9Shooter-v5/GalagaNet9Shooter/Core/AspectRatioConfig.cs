namespace GalagaNet9Shooter.Core;

/// <summary>
/// 콘솔 문자 셀의 세로/가로 비율 차이를 줄이기 위해 가로 크기를 논리 너비의 2배로 맞춥니다.
/// </summary>
public static class AspectRatioConfig
{
    public const int HorizontalScale = 2;

    public static void ConfigureConsole(int logicalWidth, int logicalHeight)
    {
        int desiredCols = Math.Max(40, logicalWidth * HorizontalScale);
        int desiredRows = Math.Max(20, logicalHeight);

        if (!OperatingSystem.IsWindows())
            return;

        try
        {
            int maxW = Math.Max(40, Console.LargestWindowWidth);
            int maxH = Math.Max(20, Console.LargestWindowHeight);
            int targetW = Math.Min(desiredCols, maxW);
            int targetH = Math.Min(desiredRows, maxH);

            if (Console.BufferWidth < targetW || Console.BufferHeight < targetH + 1)
            {
                Console.SetBufferSize(
                    Math.Max(Console.BufferWidth, targetW),
                    Math.Max(Console.BufferHeight, targetH + 1));
            }

            Console.SetWindowSize(targetW, targetH);
            Console.SetBufferSize(targetW, targetH + 1);
        }
        catch
        {
            // 호스트 콘솔 크기 제한 시 안전하게 무시
        }
    }
}
