using R3;

public class PlayerState
{
    public ReactiveProperty<int> Hp { get; }
    public ReactiveProperty<int> MaxHp { get; }
    public ReactiveProperty<int> Mana { get; }
    public ReactiveProperty<int> Coins { get; }
    public ReactiveProperty<int> Medkits { get; }
    public ReactiveProperty<bool> IsAlive { get; }

    public PlayerState(int hp, int mana, int coins, int medkits)
    {
        Hp = new ReactiveProperty<int>(hp);
        MaxHp = new ReactiveProperty<int>(hp);
        Mana = new ReactiveProperty<int>(mana);
        Coins = new ReactiveProperty<int>(coins);
        Medkits = new ReactiveProperty<int>(medkits);
        IsAlive = new ReactiveProperty<bool>(hp > 0);
    }

    public void SetHp(int value)
    {
        Hp.Value = value;
        IsAlive.Value = value > 0;
    }

    public void AddHp(int value) => SetHp(Hp.Value + value);
    public void AddMana(int value) => Mana.Value += value;
    public void SpendMana(int value) => Mana.Value = System.Math.Max(0, Mana.Value - value);
    public void AddCoins(int value) => Coins.Value += value;
    public void UseMedkit() => Medkits.Value = System.Math.Max(0, Medkits.Value - 1);
}