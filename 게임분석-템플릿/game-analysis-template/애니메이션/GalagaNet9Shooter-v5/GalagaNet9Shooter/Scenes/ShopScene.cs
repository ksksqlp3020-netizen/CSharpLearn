using GalagaNet9Shooter.Core;

namespace GalagaNet9Shooter.Scenes;

public sealed class ShopScene : IGameScene
{
    public string Id => "shop";
    private readonly SceneManager _scenes;
    private readonly GameSessionData _data;
    private int _selectedIndex;
    private string _statusMessage = "Select upgrade and press [Enter]";

    public ShopScene(SceneManager scenes, GameSessionData data)
    {
        _scenes = scenes;
        _data = data;
    }

    public void OnEnter()
    {
        _selectedIndex = 0;
        _statusMessage = "Select upgrade and press [Enter]";
    }

    public void Update(double dt, InputManager input)
    {
        if (input.IsPressed(ConsoleKey.UpArrow) || input.IsPressed(ConsoleKey.W))
        {
            _selectedIndex = (_selectedIndex + 2) % 3;
        }
        else if (input.IsPressed(ConsoleKey.DownArrow) || input.IsPressed(ConsoleKey.S))
        {
            _selectedIndex = (_selectedIndex + 1) % 3;
        }
        else if (input.IsPressed(ConsoleKey.Enter) || input.IsPressed(ConsoleKey.Spacebar))
        {
            TryPurchase(_selectedIndex);
        }
        else if (input.IsPressed(ConsoleKey.G) || input.IsPressed(ConsoleKey.Escape))
        {
            _data.ResetForRun();
            _scenes.SwitchTo("game");
        }
    }

    private void TryPurchase(int idx)
    {
        if (idx == 0)
        {
            int cost = _data.WeaponLevel * 80;
            if (_data.Credits >= cost)
            {
                _data.Credits -= cost;
                _data.WeaponLevel++;
                _statusMessage = $"Twin/Spread Cannon Lv.{_data.WeaponLevel}!";
            }
            else
            {
                _statusMessage = "Not enough credits!";
            }
        }
        else if (idx == 1)
        {
            int cost = _data.FireRateLevel * 70;
            if (_data.Credits >= cost)
            {
                _data.Credits -= cost;
                _data.FireRateLevel++;
                _statusMessage = $"Rapid Fire Lv.{_data.FireRateLevel}!";
            }
            else
            {
                _statusMessage = "Not enough credits!";
            }
        }
        else
        {
            int cost = _data.HullLevel * 75;
            if (_data.Credits >= cost)
            {
                _data.Credits -= cost;
                _data.HullLevel++;
                _statusMessage = $"Hull Armor Lv.{_data.HullLevel}!";
            }
            else
            {
                _statusMessage = "Not enough credits!";
            }
        }
    }

    public void Render(DoubleBuffer buffer)
    {
        buffer.WriteText(11, 4, "=== HANGAR UPGRADE SHOP ===", ConsoleColor.Cyan);
        buffer.WriteText(12, 7, $"Credits: {_data.Credits} CR", ConsoleColor.Green);

        string[] items =
        {
            $"1. Cannon Lv.{_data.WeaponLevel} (Cost: {_data.WeaponLevel * 80} CR)",
            $"2. Rapid  Lv.{_data.FireRateLevel} (Cost: {_data.FireRateLevel * 70} CR)",
            $"3. Hull   Lv.{_data.HullLevel} (Cost: {_data.HullLevel * 75} CR)"
        };

        for (int i = 0; i < items.Length; i++)
        {
            bool sel = i == _selectedIndex;
            ConsoleColor fg = sel ? ConsoleColor.Yellow : ConsoleColor.Gray;
            string prefix = sel ? "> " : "  ";
            buffer.WriteText(6, 11 + i * 3, prefix + items[i], fg);
        }

        buffer.WriteText(6, 22, _statusMessage, ConsoleColor.Magenta);
        buffer.WriteText(6, 26, "[W/S / Up/Down] Move | [Enter] Buy", ConsoleColor.White);
        buffer.WriteText(6, 28, "[G / Esc] Launch Game", ConsoleColor.Cyan);
    }
}
