using GalagaNet9Shooter.Core;

namespace GalagaNet9Shooter.Game;

public enum BossPatternType
{
    FormationHover = 0,
    DiveBombArc = 1,
    SpiralFanBarrage = 2,
    TractorBeamSweep = 3,
    TwinWingSplitRush = 4
}

public sealed class EnemyProjectile
{
    public double X;
    public double Y;
    public double Vx;
    public double Vy;
    public SpriteAnimator Animator;
    public CollisionComponent Collider;

    public EnemyProjectile(double x, double y, double vx, double vy)
    {
        X = x;
        Y = y;
        Vx = vx;
        Vy = vy;
        var frames = new[]
        {
            new SpriteFrame(new[] { "o" }, ConsoleColor.Magenta),
            new SpriteFrame(new[] { "*" }, ConsoleColor.Yellow)
        };
        Animator = new SpriteAnimator(frames, 0.1, loop: true);
        Collider = new CollisionComponent(1, 1);
    }
}

/// <summary>
/// 갤러그 스타일 보스 개체와 5가지 고유 패턴(FormationHover, DiveBombArc, SpiralFanBarrage, TractorBeamSweep, TwinWingSplitRush)을 관리합니다.
/// </summary>
public sealed class GalagaBoss
{
    public double X { get; private set; }
    public double Y { get; private set; }
    public int Hp { get; private set; }
    public int MaxHp { get; }
    public bool IsDefeated => Hp <= 0;

    public BossPatternType CurrentPattern { get; private set; } = BossPatternType.FormationHover;
    public int PatternIndex => (int)CurrentPattern + 1;

    private double _patternTimer;
    private double _subTimer;
    private double _originX;
    private double _originY;
    private double _phaseAngle;
    private int _sweepDir = 1;

    private readonly SpriteAnimator _idleAnim;
    private readonly SpriteAnimator _rageAnim;
    public CollisionComponent Collider { get; }

    public GalagaBoss(double startX, double startY, int maxHp = 90)
    {
        X = startX;
        Y = startY;
        _originX = startX;
        _originY = startY;
        MaxHp = maxHp;
        Hp = maxHp;

        var idleFrames = new[]
        {
            new SpriteFrame(new[]
            {
                "../VV/..",
                ".<[OO]>.",
                "/==MM==/",
                "(_/)/(_/"
            }, ConsoleColor.Yellow),
            new SpriteFrame(new[]
            {
                "../VV/..",
                ".<[oo]>.",
                "/==MM==/",
                "/_/)/_/"
            }, ConsoleColor.Red)
        };

        var rageFrames = new[]
        {
            new SpriteFrame(new[]
            {
                ".<####>.",
                "/[OOOO]/",
                "==XXXX==",
                "(_/||(_/"
            }, ConsoleColor.Magenta),
            new SpriteFrame(new[]
            {
                ".>####<.",
                "/[oooo]/",
                "==XXXX==",
                "/_/||/_/"
            }, ConsoleColor.Yellow)
        };

        _idleAnim = new SpriteAnimator(idleFrames, 0.14, loop: true);
        _rageAnim = new SpriteAnimator(rageFrames, 0.09, loop: true);
        Collider = new CollisionComponent(idleFrames[0].Width, idleFrames[0].Height);
    }

    public void TakeDamage(int dmg)
    {
        Hp = Math.Max(0, Hp - dmg);
    }

    public void Update(double dt, double playerX, double playerY, int worldWidth, int worldHeight, List<EnemyProjectile> enemyBullets)
    {
        if (IsDefeated) return;

        _idleAnim.Update(dt);
        _rageAnim.Update(dt);

        _patternTimer += dt;
        _subTimer += dt;

        if (_patternTimer >= 4.2)
        {
            _patternTimer = 0;
            _subTimer = 0;
            _phaseAngle = 0;
            CurrentPattern = (BossPatternType)(((int)CurrentPattern + 1) % 5);
            X = Math.Clamp(X, 6, worldWidth - Collider.Width - 6);
            Y = Math.Clamp(Y, 4, 14);
        }

        switch (CurrentPattern)
        {
            case BossPatternType.FormationHover:
            {
                _phaseAngle += dt * 3.0;
                X = _originX + Math.Cos(_phaseAngle) * 10.0;
                Y = _originY + Math.Sin(_phaseAngle * 2.0) * 1.6;

                if (_subTimer >= 0.85)
                {
                    _subTimer = 0;
                    double cx = X + Collider.Width * 0.5;
                    double cy = Y + Collider.Height;
                    double dx = (playerX + 1.5) - cx;
                    double dy = Math.Max(6.0, playerY - cy);
                    double len = Math.Sqrt(dx * dx + dy * dy);
                    double speed = 17.0;
                    enemyBullets.Add(new EnemyProjectile(cx, cy, (dx / len) * speed, (dy / len) * speed));
                }
                break;
            }

            case BossPatternType.DiveBombArc:
            {
                double t = Math.Clamp(_patternTimer / 4.2, 0.0, 1.0);
                double arc = Math.Sin(t * Math.PI);
                double targetOffset = (playerX - _originX) * 0.75;
                X = _originX + targetOffset * arc + Math.Sin(t * Math.PI * 2.0) * 5.0;
                Y = _originY + arc * (worldHeight - 16);

                if (_subTimer >= 0.65)
                {
                    _subTimer = 0;
                    enemyBullets.Add(new EnemyProjectile(X + Collider.Width * 0.5, Y + Collider.Height, -5.0, 15.0));
                    enemyBullets.Add(new EnemyProjectile(X + Collider.Width * 0.5, Y + Collider.Height, 5.0, 15.0));
                }
                break;
            }

            case BossPatternType.SpiralFanBarrage:
            {
                X = _originX + Math.Sin(_patternTimer * 2.2) * 8.0;
                Y = _originY;

                if (_subTimer >= 0.45)
                {
                    _subTimer = 0;
                    double baseAngle = Math.PI * 0.5 + Math.Sin(_patternTimer * 3.5) * 0.55;
                    for (int i = -2; i <= 2; i++)
                    {
                        double ang = baseAngle + i * 0.24;
                        double spd = 14.5;
                        enemyBullets.Add(new EnemyProjectile(
                            X + Collider.Width * 0.5,
                            Y + Collider.Height,
                            Math.Cos(ang) * spd,
                            Math.Sin(ang) * spd));
                    }
                }
                break;
            }

            case BossPatternType.TractorBeamSweep:
            {
                Y = _originY + 2.0;
                X += _sweepDir * 18.0 * dt;
                if (X <= 3)
                {
                    X = 3;
                    _sweepDir = 1;
                }
                else if (X >= worldWidth - Collider.Width - 3)
                {
                    X = worldWidth - Collider.Width - 3;
                    _sweepDir = -1;
                }

                if (_subTimer >= 0.16)
                {
                    _subTimer = 0;
                    enemyBullets.Add(new EnemyProjectile(X + Collider.Width * 0.5, Y + Collider.Height, 0, 18.0));
                }
                break;
            }

            case BossPatternType.TwinWingSplitRush:
            {
                double wave = Math.Sin(_patternTimer * Math.PI * 2.5);
                X = _originX + wave * 14.0;
                Y = _originY + Math.Abs(wave) * 7.5;

                if (_subTimer >= 0.5)
                {
                    _subTimer = 0;
                    double cx = X + Collider.Width * 0.5;
                    double cy = Y + Collider.Height;
                    enemyBullets.Add(new EnemyProjectile(cx - 3, cy, -8.5, 16.0));
                    enemyBullets.Add(new EnemyProjectile(cx + 3, cy, 8.5, 16.0));
                    enemyBullets.Add(new EnemyProjectile(cx, cy, 0, 19.0));
                }
                break;
            }
        }

        X = Math.Clamp(X, 2, worldWidth - Collider.Width - 2);
        Y = Math.Clamp(Y, 2, worldHeight - Collider.Height - 4);
    }

    public void Render(DoubleBuffer buffer)
    {
        if (IsDefeated) return;
        var anim = Hp <= MaxHp / 2 ? _rageAnim : _idleAnim;
        anim.Draw(buffer, X, Y);
        Collider.SyncToSprite(anim.CurrentFrame);
    }
}
