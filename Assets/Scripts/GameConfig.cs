using UnityEngine;

[CreateAssetMenu(menuName = "R3 Homework/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Scene 1")]
    public int atomicStartHp = 100;
    public int atomicStartMedkits = 3;
    public int atomicHealAmount = 25;
    [Range(0f, 1f)] public float atomicLowHpPercent = 0.3f;

    [Header("Scene 2")]
    public int statusStartHp = 100;
    public int statusStartMana = 50;
    public int statusStartCoins = 10;
    public int spellManaCost = 20;
    public int spellDamage = 15;
    [Range(0f, 1f)] public float statusLowHpPercent = 0.25f;

    [Header("Cooldown")]
    public float spellCooldownSeconds = 3f;

    [Header("UI Colors")]
    public Color normalColor = Color.white;
    public Color warningColor = new Color(1f, 0.35f, 0.35f);
}