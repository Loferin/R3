using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private GameConfig config;
    public PlayerState State { get; private set; }

    private void Awake()
    {
        State = new PlayerState(config.atomicStartHp, 0, 0, config.atomicStartMedkits);
    }

    public void Damage(int value)
    {
        if (!State.IsAlive.Value) return;
        State.SetHp(Mathf.Max(0, State.Hp.Value - value));
    }

    public void Heal()
    {
        if (!State.IsAlive.Value) return;
        if (State.Medkits.Value <= 0) return;

        State.UseMedkit();
        State.SetHp(Mathf.Min(State.MaxHp.Value, State.Hp.Value + config.atomicHealAmount));
    }
}