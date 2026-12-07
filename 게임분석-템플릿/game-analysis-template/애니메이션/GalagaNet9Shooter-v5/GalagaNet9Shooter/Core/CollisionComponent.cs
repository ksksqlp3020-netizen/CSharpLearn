namespace GalagaNet9Shooter.Core;

/// <summary>
/// 스프라이트 크기(너비/높이)에 맞춰 충돌 영역을 계산하고 판정하는 컴포넌트입니다.
/// </summary>
public sealed class CollisionComponent
{
    public double OffsetX { get; set; }
    public double OffsetY { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public CollisionComponent(int width, int height, double offsetX = 0, double offsetY = 0, double shrinkX = 0, double shrinkY = 0)
    {
        Width = Math.Max(1, width - (int)Math.Round(shrinkX));
        Height = Math.Max(1, height - (int)Math.Round(shrinkY));
        OffsetX = offsetX + shrinkX * 0.5;
        OffsetY = offsetY + shrinkY * 0.5;
    }

    public void SyncToSprite(SpriteFrame frame, double shrinkX = 0, double shrinkY = 0)
    {
        Width = Math.Max(1, frame.Width - (int)Math.Round(shrinkX));
        Height = Math.Max(1, frame.Height - (int)Math.Round(shrinkY));
        OffsetX = shrinkX * 0.5;
        OffsetY = shrinkY * 0.5;
    }

    public bool Overlaps(double selfX, double selfY, CollisionComponent other, double otherX, double otherY)
    {
        double ax1 = selfX + OffsetX;
        double ay1 = selfY + OffsetY;
        double ax2 = ax1 + Width;
        double ay2 = ay1 + Height;

        double bx1 = otherX + other.OffsetX;
        double by1 = otherY + other.OffsetY;
        double bx2 = bx1 + other.Width;
        double by2 = by1 + other.Height;

        return ax1 < bx2 && ax2 > bx1 && ay1 < by2 && ay2 > by1;
    }
}
