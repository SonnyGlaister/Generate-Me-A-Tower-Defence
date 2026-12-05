using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillPointsView : MonoBehaviour
{
    [Tooltip("Inner object that pops/shakes (not a layout-controlled root).")]
    public RectTransform content;
    public TextMeshProUGUI valueText;
    public TooltipTrigger tooltip;
    public float countDuration = 0.35f;
    [Tooltip("At or below this many skill points the number shows in the warning colour.")]
    public int lowAt = 2;

    [Header("Breach feedback")]
    [Tooltip("Full-screen Image with the vignette sprite, Raycast Target OFF.")]
    public Image damageVignette;
    public float vignetteDuration = 0.6f;

    private GameController gc;
    private int lastValue;
    private int shownValue;
    private Tween countTween;

    private void Start()
    {
        gc = GameController.Instance;
        GameStrings s = GameStrings.Current;

        if (damageVignette != null)
        {
            damageVignette.raycastTarget = false;
            damageVignette.color = Color.clear;
        }

        if (tooltip != null) tooltip.Provider = () =>
            (s.skillPointsName, string.Format(s.skillPointsTooltip, s.baseName), (Color?)UITheme.Current.skillPoints);

        gc.SkillPointsChanged += OnSkillPoints;
        gc.PurchaseFailed += OnPurchaseFailed;
        gc.BaseHit += OnBaseHit;

        lastValue = shownValue = gc.SkillPoints;
        valueText.text = shownValue.ToString();
        valueText.color = RestColor(gc.SkillPoints);
    }

    private void OnDestroy()
    {
        if (gc == null) return;
        gc.SkillPointsChanged -= OnSkillPoints;
        gc.PurchaseFailed -= OnPurchaseFailed;
        gc.BaseHit -= OnBaseHit;
    }

    private Color RestColor(int value) =>
        value <= lowAt ? UITheme.Current.warning : UITheme.Current.textPrimary;

    private void OnSkillPoints(int value)
    {
        int delta = value - lastValue;
        lastValue = value;

        countTween?.Kill();
        countTween = DOTween.To(() => shownValue, v =>
        {
            shownValue = v;
            valueText.text = v.ToString();
        }, value, countDuration).SetUpdate(true).SetLink(gameObject);

        valueText.DOKill();
        valueText.DOColor(RestColor(value), 0.2f).SetUpdate(true);

        if (delta > 0)
        {
            content.DOKill(true);
            content.DOPunchScale(Vector3.one * 0.08f, 0.2f, 1, 0f).SetUpdate(true);
            if (FloatingTextPool.Instance != null)
                FloatingTextPool.Instance.SpawnScreen($"+{delta}", UITheme.Current.skillPoints,
                    (Vector2)valueText.rectTransform.position + new Vector2(0f, 30f), 0.8f);
        }
    }

    private void OnPurchaseFailed(int cost)
    {
        UITheme t = UITheme.Current;

        valueText.DOKill();
        valueText.color = t.danger;
        valueText.DOColor(RestColor(gc.SkillPoints), 0.4f).SetUpdate(true);

        content.DOKill(true);
        content.DOShakeAnchorPos(0.25f, 6f, 20).SetUpdate(true);
    }

    // A model reached HQ (runs right after SkillPointsChanged)
    private void OnBaseHit(EnemyDefinition who, int lost)
    {
        UITheme t = UITheme.Current;
        GameStrings s = GameStrings.Current;

        content.DOKill(true);
        content.DOShakeAnchorPos(0.35f, 10f, 20).SetUpdate(true);

        valueText.DOKill();
        valueText.color = t.danger;
        valueText.DOColor(RestColor(gc.SkillPoints), 0.6f).SetUpdate(true);

        if (lost > 0 && FloatingTextPool.Instance != null)
            FloatingTextPool.Instance.SpawnScreen($"-{lost}", t.danger,
                (Vector2)valueText.rectTransform.position + new Vector2(0f, -30f), 0.9f);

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
