using System;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusPanelUI : MonoBehaviour
{
    [SerializeField] private GameConfig config;

    [Header("UI")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text manaText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button castSpellButton;
    [SerializeField] private Button damageButton;
    [SerializeField] private Button addManaButton;
    [SerializeField] private Button addCoinsButton;

    private PlayerState state;
    private ReactiveProperty<bool> isCooldown;
    private IDisposable uiDisposables;
    private IDisposable cooldownDisposable;

    private void Awake()
    {
        state = new PlayerState(
            config.statusStartHp,
            config.statusStartMana,
            config.statusStartCoins,
            0
        );

        isCooldown = new ReactiveProperty<bool>(false);
    }

    private void Start()
    {
        var builder = Disposable.CreateBuilder();

        state.Hp
            .Subscribe(hp =>
            {
                hpText.text = $"HP: {hp}/{state.MaxHp.Value}";
                hpText.color = ((float)hp / state.MaxHp.Value) <= config.statusLowHpPercent
                    ? config.warningColor
                    : config.normalColor;
            })
            .AddTo(ref builder);

        state.Mana
            .Subscribe(v => manaText.text = $"Mana: {v}")
            .AddTo(ref builder);

        state.Coins
            .Subscribe(v => coinsText.text = $"Coins: {v}")
            .AddTo(ref builder);

        Observable.CombineLatest(
                state.Hp.Select(hp => (float)hp / state.MaxHp.Value),
                state.IsAlive,
                (hpPercent, alive) => alive && hpPercent < config.statusLowHpPercent
            )
            .Subscribe(show => warningText.gameObject.SetActive(show))
            .AddTo(ref builder);

        state.IsAlive
            .Subscribe(alive => gameOverPanel.SetActive(!alive))
            .AddTo(ref builder);

        Observable.CombineLatest(
                state.Mana,
                state.IsAlive,
                isCooldown,
                (mana, alive, cooldown) => alive && mana >= config.spellManaCost && !cooldown
            )
            .Subscribe(canCast => castSpellButton.interactable = canCast)
            .AddTo(ref builder);

        castSpellButton.onClick.AddListener(CastSpell);
        damageButton.onClick.AddListener(() => Damage(15));
        addManaButton.onClick.AddListener(() => state.AddMana(10));
        addCoinsButton.onClick.AddListener(() => state.AddCoins(1));

        warningText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);
        cooldownText.text = "";

        uiDisposables = builder.Build();
    }

    private void CastSpell()
    {
        if (!state.IsAlive.Value) return;
        if (state.Mana.Value < config.spellManaCost) return;
        if (isCooldown.Value) return;

        state.SpendMana(config.spellManaCost);
        Damage(config.spellDamage);
        StartCooldown();
    }

    private void Damage(int value)
    {
        if (!state.IsAlive.Value) return;
        state.SetHp(Mathf.Max(0, state.Hp.Value - value));
    }

    private void StartCooldown()
    {
        if (cooldownDisposable != null)
        {
            cooldownDisposable.Dispose();
            cooldownDisposable = null;
        }

        isCooldown.Value = true;
        cooldownText.text = $"Cooldown: {Mathf.CeilToInt(config.spellCooldownSeconds)}s";

        cooldownDisposable = Observable.Timer(TimeSpan.FromSeconds(config.spellCooldownSeconds))
            .Subscribe(_ =>
            {
                isCooldown.Value = false;
                cooldownText.text = "";
                cooldownDisposable?.Dispose();
                cooldownDisposable = null;
            });
    }

    private void OnDestroy()
    {
        uiDisposables?.Dispose();
        cooldownDisposable?.Dispose();

        castSpellButton.onClick.RemoveAllListeners();
        damageButton.onClick.RemoveAllListeners();
        addManaButton.onClick.RemoveAllListeners();
        addCoinsButton.onClick.RemoveAllListeners();
    }
}