using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillPointsView : MonoBehaviour
{
    [Tooltip("Inner object that pops/shakes.")]
    public RectTransform content;
    public TextMeshProUGUI label;
    public TextMeshProUGUI valueText;
    [Tooltip("Recent gains/losses under the number, e.g. +12 or -3 BREACH.")]
    public TextMeshProUGUI deltaText;
    [Tooltip("Diamond above the number. Gold, or pink when low.")]
    public Image icon;
    public TooltipTrigger tooltip;
    public float countDuration = 0.35f;
    public float deltaHold = 1.2f;
    [Tooltip("At or below this many skill points the hub and frame turn pink.")]
    public int lowAt = 2;

    [Header("Breach feedback")]
    [Tooltip("Full-screen Image under the frame, Raycast Target OFF.")]
    public Image damageVignette;
    public float vignetteDuration = 0.6f;

    private GameController gc;
    private int lastValue;
    private int shownValue;
    private int delta;
    private float deltaUntil;
    private Tween countTween;

    private bool Low => gc.SkillPoints <= lowAt;
    private Color RestColor => Low ? UITheme.Current.danger : UITheme.Current.skillPoints;

    private void Start()
    {
        gc = GameController.Instance;
        GameStrings s = GameStrings.Current;

        if (damageVignette != null)
        {
            damageVignette.raycastTarget = false;
            damageVignette.color = Color.clear;
        }
        if (label != null) label.text = s.skillPointsName.ToUpperInvariant();
        if (deltaText != null) deltaText.text = "";
        if (tooltip != null) tooltip.Provider = () =>
            (s.skillPointsName, string.Format(s.skillPointsTooltip, s.baseName), (Color?)UITheme.Current.skillPoints);

        gc.SkillPointsChanged += OnSkillPoints;
        gc.PurchaseFailed += OnPurchaseFailed;
        gc.BaseHit += OnBaseHit;

        lastValue = shownValue = gc.SkillPoints;
        valueText.text = shownValue.ToString();
        valueText.color = RestColor;
    }

    private void OnDestroy()
    {
        if (gc == null) return;
        gc.SkillPointsChanged -= OnSkillPoints;
        gc.PurchaseFailed -= OnPurchaseFailed;
        gc.BaseHit -= OnBaseHit;
    }

    private void Update()
    {
        if (HUDFrame.Instance != null) HUDFrame.Instance.SetAlarm(Low && !gc.IsGameOver);
        if (icon != null) icon.color = RestColor;

        if (deltaText == null) return;
        float left = deltaUntil - Time.unscaledTime;
        if (left <= 0f) delta = 0;
        deltaText.alpha = Mathf.Clamp01(left * 3f);
    }

    private void OnSkillPoints(int value)
    {
        int change = value - lastValue;
        lastValue = value;

        countTween?.Kill();
        countTween = DOTween.To(() => shownValue, v =>
        {
            shownValue = v;
            valueText.text = v.ToString();
        }, value, countDuration).SetUpdate(true).SetLink(gameObject);

        FlashTo(RestColor);
        ShowDelta(change);

        if (change > 0)
        {
            content.DOKill(true);
            content.DOPunchScale(Vector3.one * 0.06f, 0.2f, 1, 0f).SetUpdate(true);
        }
    }

    private void ShowDelta(int change)
    {
        if (deltaText == null || change == 0) return;
        if (delta != 0 && delta > 0 != change > 0) delta = 0;
        delta += change;
        deltaUntil = Time.unscaledTime + deltaHold;
        deltaText.text = delta > 0 ? $"+{delta}" : delta.ToString();
        deltaText.color = delta > 0 ? UITheme.Current.success : UITheme.Current.danger;
    }

    private void FlashTo(Color rest, float time = 0.25f)
    {
        valueText.DOKill();
        valueText.DOColor(rest, time).SetUpdate(true);
    }

    private void OnPurchaseFailed(int cost)
    {
        valueText.color = UITheme.Current.danger;
        FlashTo(RestColor, 0.4f);
        content.DOKill(true);
        content.DOShakeAnchorPos(0.25f, 6f, 20).SetUpdate(true);
    }

    private void OnBaseHit(EnemyDefinition who, int lost)
    {
        UITheme t = UITheme.Current;
        GameStrings s = GameStrings.Current;

        content.DOKill(true);
        content.DOShakeAnchorPos(0.35f, 10f, 20).SetUpdate(true);
        valueText.DOKill();
        valueText.color = t.danger;
        FlashTo(RestColor, 0.6f);

        if (deltaText != null && lost > 0) deltaText.text += " " + s.breachTag;

        if (damageVignette != null)
        {
            Color tint = who != null && who.faction != null ? Color.Lerp(t.danger, who.faction.color, 0.35f) : t.danger;
            tint.a = 0.55f;
            damageVignette.DOKill();
            damageVignette.color = tint;
            damageVignette.DOFade(0f, vignetteDuration).SetUpdate(true);
        }

        gc.ShowMessage(string.Format(s.baseHitFormat, who != null ? who.displayName : "?", s.baseName, lost), MessageType.Danger);
    }
}
