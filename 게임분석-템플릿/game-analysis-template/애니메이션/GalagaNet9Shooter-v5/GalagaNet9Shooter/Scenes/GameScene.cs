using GalagaNet9Shooter.Core;
using GalagaNet9Shooter.Game;

namespace GalagaNet9Shooter.Scenes;

public sealed class GameScene : IGameScene
{
    public string Id => "game";

    private readonly SceneManager _scenes;
    private readonly GameSessionData _data;

    private double _playerX;
    private double _playerY;
    private int _hp;
    private double _fireTimer;
    private double _invulnTimer;

    private readonly SpriteAnimator _playerAnim;
    private readonly CollisionComponent _playerCollider;

    private GalagaBoss? _boss;
    private readonly List<PlayerBullet> _playerBullets = new();
    private readonly List<EnemyProjectile> _enemyBullets = new();
    private readonly List<ExplosionEffect> _explosions = new();
    private readonly List<StarParticle> _stars = new();

    private readonly Random _rng = new();

    private sealed class PlayerBullet
    {
        public double X;
        public double Y;
        public double Vy;
        public SpriteAnimator Animator;
        public CollisionComponent Collider;

        public PlayerBullet(double x, double y, double vy, int level)
        {
            X = x;
            Y = y;
            Vy = vy;
            var color = level >= 3 ? ConsoleColor.Yellow : (level == 2 ? ConsoleColor.Cyan : ConsoleColor.White);
            Animator = new SpriteAnimator(new[]
            {
                new SpriteFrame(new[] { "|" }, color),
                new SpriteFrame(new[] { "!" }, color)
            }, 0.08, loop: true);
            Collider = new CollisionComponent(1, 1);
        }
    }

    private sealed class ExplosionEffect
    {
        public double X;
        public double Y;
        public SpriteAnimator Animator;

        public ExplosionEffect(double x, double y)
        {
            X = x;
            Y = y;
            Animator = new SpriteAnimator(new[]
            {
                new SpriteFrame(new[] { ".*.", "*+*", ".*." }, ConsoleColor.Yellow),
                new SpriteFrame(new[] { "*.*", ".#.", "*.*" }, ConsoleColor.Red),
                new SpriteFrame(new[] { "...", ".+.", "..." }, ConsoleColor.DarkGray)
            }, 0.07, loop: false);
        }

        public bool IsDone => Animator.IsFinished;
    }

    private sealed class StarParticle
    {
        public double X;
        public double Y;
        public double Speed;
        public char Glyph;
        public ConsoleColor Color;
    }

    public GameScene(SceneManager scenes, GameSessionData data)
    {
        _scenes = scenes;
        _data = data;

        var frames = new[]
        {
            new SpriteFrame(new[] { "..^..", "./|/.", "<|||>" }, ConsoleColor.Cyan),
            new SpriteFrame(new[] { "..^..", "./|/.", "<|!|>" }, ConsoleColor.White)
        };
        _playerAnim = new SpriteAnimator(frames, 0.12, loop: true);
        _playerCollider = new CollisionComponent(frames[0].Width, frames[0].Height, shrinkX: 1, shrinkY: 1);

        for (int i = 0; i < 28; i++)
        {
            _stars.Add(new StarParticle
            {
                X = _rng.Next(1, 43),
                Y = _rng.Next(2, 36),
                Speed = 8.0 + _rng.NextDouble() * 14.0,
                Glyph = i % 3 == 0 ? '+' : '.',
                Color = i % 2 == 0 ? ConsoleColor.DarkGray : ConsoleColor.DarkBlue
            });
        }
    }

    public void OnEnter()
    {
        _playerX = 20;
        _playerY = 31;
        _hp = _data.MaxHull;
        _fireTimer = 0;
        _invulnTimer = 0;
        _playerBullets.Clear();
        _enemyBullets.Clear();
        _explosions.Clear();
        _boss = new GalagaBoss(18, 5, maxHp: 85 + (_data.WaveReached - 1) * 25);
    }

    public void Update(double dt, InputManager input)
    {
        if (_invulnTimer > 0)
            _invulnTimer = Math.Max(0, _invulnTimer - dt);

        _playerAnim.Update(dt);
        _playerCollider.SyncToSprite(_playerAnim.CurrentFrame, shrinkX: 1, shrinkY: 1);

        foreach (var s in _stars)
        {
            s.Y += s.Speed * dt;
            if (s.Y >= 37)
            {
                s.Y = 2;
                s.X = _rng.Next(1, 43);
            }
        }

        double moveSpeed = 24.0;
        double dx = 0;
        double dy = 0;
        if (input.IsHeld(ConsoleKey.LeftArrow) || input.IsHeld(ConsoleKey.A)) dx -= 1;
        if (input.IsHeld(ConsoleKey.RightArrow) || input.IsHeld(ConsoleKey.D)) dx += 1;
        if (input.IsHeld(ConsoleKey.UpArrow) || input.IsHeld(ConsoleKey.W)) dy -= 0.75;
        if (input.IsHeld(ConsoleKey.DownArrow) || input.IsHeld(ConsoleKey.S)) dy += 0.75;

        if (dx != 0 && dy != 0)
        {
            dx *= 0.7071;
            dy *= 0.7071;
        }

        _playerX = Math.Clamp(_playerX + dx * moveSpeed * dt, 1, 44 - _playerCollider.Width - 1);
        _playerY = Math.Clamp(_playerY + dy * moveSpeed * dt, 14, 37 - _playerCollider.Height);

        _fireTimer = Math.Max(0, _fireTimer - dt);
        bool wantsFire = input.IsHeld(ConsoleKey.Spacebar) || input.IsHeld(ConsoleKey.Z) || input.IsPressed(ConsoleKey.Spacebar) || input.IsPressed(ConsoleKey.Z);
        if (wantsFire && _fireTimer <= 0)
        {
            _fireTimer = _data.FireCooldownSeconds;
            double noseX = _playerX + 2;
            double noseY = _playerY - 1;
            _playerBullets.Add(new PlayerBullet(noseX, noseY, -34.0, _data.WeaponLevel));
            if (_data.WeaponLevel >= 2)
            {
                _playerBullets.Add(new PlayerBullet(_playerX, _playerY, -32.0, _data.WeaponLevel));
                _playerBullets.Add(new PlayerBullet(_playerX + 4, _playerY, -32.0, _data.WeaponLevel));
            }
        }

        if (_boss != null && !_boss.IsDefeated)
        {
            _boss.Update(dt, _playerX, _playerY, 44, 38, _enemyBullets);
        }

        int bulletDamage = 4 + (_data.WeaponLevel - 1) * 2;
        for (int i = _playerBullets.Count - 1; i >= 0; i--)
        {
            var b = _playerBullets[i];
            b.Y += b.Vy * dt;
            b.Animator.Update(dt);

            if (b.Y < 1)
            {
                _playerBullets.RemoveAt(i);
                continue;
            }

            if (_boss != null && !_boss.IsDefeated &&
                b.Collider.Overlaps(b.X, b.Y, _boss.Collider, _boss.X, _boss.Y))
            {
                _boss.TakeDamage(bulletDamage);
                _data.Score += 15;
                _playerBullets.RemoveAt(i);

                if (_boss.IsDefeated)
                {
                    _explosions.Add(new ExplosionEffect(_boss.X + 2, _boss.Y));
                    _data.Score += 1000;
                    _data.Credits += 120;
                    _data.WaveReached += 1;
                    _data.IsVictory = true;
                    _scenes.SwitchTo("result");
                    return;
                }
            }
        }

        for (int i = _enemyBullets.Count - 1; i >= 0; i--)
        {
            var eb = _enemyBullets[i];
            eb.X += eb.Vx * dt;
            eb.Y += eb.Vy * dt;
            eb.Animator.Update(dt);

            if (eb.X < 0 || eb.X >= 44 || eb.Y < 1 || eb.Y >= 38)
            {
                _enemyBullets.RemoveAt(i);
                continue;
            }

            if (_invulnTimer <= 0 &&
                eb.Collider.Overlaps(eb.X, eb.Y, _playerCollider, _playerX, _playerY))
            {
                _enemyBullets.RemoveAt(i);
                _hp--;
                _invulnTimer = 1.0;
                _explosions.Add(new ExplosionEffect(_playerX, _playerY));

                if (_hp <= 0)
                {
                    _data.Credits += 40;
                    _data.IsVictory = false;
                    _scenes.SwitchTo("result");
                    return;
                }
            }
        }

        if (_boss != null && !_boss.IsDefeated && _invulnTimer <= 0 &&
            _playerCollider.Overlaps(_playerX, _playerY, _boss.Collider, _boss.X, _boss.Y))
        {
            _hp--;
            _invulnTimer = 1.0;
            _explosions.Add(new ExplosionEffect(_playerX, _playerY));
            if (_hp <= 0)
            {
                _data.Credits += 40;
                _data.IsVictory = false;
                _scenes.SwitchTo("result");
                return;
            }
        }

        for (int i = _explosions.Count - 1; i >= 0; i--)
        {
            _explosions[i].Animator.Update(dt);
            if (_explosions[i].IsDone)
            {
                _explosions.RemoveAt(i);
            }
        }
    }

    public void Render(DoubleBuffer buffer)
    {
        foreach (var s in _stars)
        {
            buffer.SetCell((int)Math.Round(s.X), (int)Math.Round(s.Y), s.Glyph, s.Color);
        }

        _boss?.Render(buffer);

        foreach (var b in _playerBullets)
        {
            b.Animator.Draw(buffer, b.X, b.Y);
        }

        foreach (var eb in _enemyBullets)
        {
            eb.Animator.Draw(buffer, eb.X, eb.Y);
        }

        if (_invulnTimer <= 0 || (((int)(_invulnTimer * 16)) % 2 == 0))
        {
            _playerAnim.Draw(buffer, _playerX, _playerY);
        }

        foreach (var ex in _explosions)
        {
            ex.Animator.Draw(buffer, ex.X, ex.Y);
        }

        int bossHp = _boss?.Hp ?? 0;
        int bossMax = _boss?.MaxHp ?? 1;
        int patNum = _boss?.PatternIndex ?? 1;
        buffer.WriteText(1, 0, $"HP:{_hp}/{_data.MaxHull} SC:{_data.Score} P:{patNum}/5 B:{bossHp}/{bossMax}", ConsoleColor.White);
    }
}
