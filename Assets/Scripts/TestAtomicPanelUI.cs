using System;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestAtomicPanelUI : MonoBehaviour
{
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private GameConfig config;

    [Header("UI")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text medkitsText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button healButton;
    [SerializeField] private Button damageButton;

    private IDisposable disposables;

    private void Start()
    {
        var builder = Disposable.CreateBuilder();

        healthSystem.State.Hp
            .Subscribe(hp => hpText.text = $"HP: {hp}/{healthSystem.State.MaxHp.Value}")
            .AddTo(ref builder);

        healthSystem.State.Medkits
            .Subscribe(v => medkitsText.text = $"Medkits: {v}")
            .AddTo(ref builder);

        Observable.CombineLatest(
                healthSystem.State.Hp.Select(hp => (float)hp / healthSystem.State.MaxHp.Value),
                healthSystem.State.IsAlive,
                (hpPercent, alive) => alive && hpPercent <= config.atomicLowHpPercent
            )
            .Subscribe(show => warningText.gameObject.SetActive(show))
            .AddTo(ref builder);

        healthSystem.State.IsAlive
            .Subscribe(alive => gameOverPanel.SetActive(!alive))
            .AddTo(ref builder);

        Observable.CombineLatest(
                healthSystem.State.Hp,
                healthSystem.State.Medkits,
                healthSystem.State.IsAlive,
                (hp, medkits, alive) => alive && medkits > 0 && hp > 0
            )
            .Subscribe(canHeal => healButton.interactable = canHeal)
            .AddTo(ref builder);

        healButton.onClick.AddListener(healthSystem.Heal);
        damageButton.onClick.AddListener(() => healthSystem.Damage(20));

        warningText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);

        disposables = builder.Build();
    }

    private void OnDestroy()
    {
        disposables?.Dispose();
        healButton.onClick.RemoveAllListeners();
        damageButton.onClick.RemoveAllListeners();
    }
}