using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// AI pressure bar; full bar locks branch and resets
public class PressureMeter : MonoBehaviour
{
    [Tooltip("Inner object that gets shaken (not the layout-controlled root).")]
    public RectTransform content;
    [Tooltip("Image with Image Type = Filled, Fill Method = Horizontal.")]
    public Image fill;
    [Tooltip("Optional: shows 'AI Pressure'.")]
    public TextMeshProUGUI label;
    public TextMeshProUGUI statusText;
    [Tooltip("Optional: STAGE 1/3.")]
    public TextMeshProUGUI stageText;
    [Tooltip("Optional: pulses when the next stage is close.")]
    public Image warningIcon;
    public TooltipTrigger tooltip;
    [Tooltip("Thin vertical line inside the bar (can start disabled). One copy is made per stage.")]
    public RectTransform stageMarkerTemplate;
    [Tooltip("How close (0-1 of the bar) to the next stage before the warning shows.")]
    [Range(0f, 1f)] public float warnWithin = 0.12f;

    private GameController gc;
    private PerkManager pm;

    private void Start()
    {
        gc = GameController.Instance;
        pm = PerkManager.Instance;

        if (label != null) label.text = GameStrings.Current.pressureLabel;
        if (tooltip != null) tooltip.Provider = TooltipContent;
        BuildMarkers();
        fill.fillAmount = 0f;

        gc.PressureAdded += OnPressureAdded;
        pm.PerkRevoked += OnPerkRevoked;
        pm.BranchLocked += OnBranchLocked;
    }

    private void OnDestroy()
    {
        if (gc != null) gc.PressureAdded -= OnPressureAdded;
        if (pm == null) return;
        pm.PerkRevoked -= OnPerkRevoked;
        pm.BranchLocked -= OnBranchLocked;
    }

    private void BuildMarkers()
    {
        if (stageMarkerTemplate == null || gc.pressureStages == null) return;
        stageMarkerTemplate.gameObject.SetActive(false);

        foreach (PressureStage stage in gc.pressureStages)
        {
            if (stage.at <= 0f || stage.at >= 1f) continue;
            RectTransform marker = Instantiate(stageMarkerTemplate, stageMarkerTemplate.parent);
            marker.anchorMin = new Vector2(stage.at, 0f);
            marker.anchorMax = new Vector2(stage.at, 1f);
            marker.anchoredPosition = Vector2.zero;
            marker.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        UITheme t = UITheme.Current;
        float k = gc.Pressure01;
        PressureStage next = gc.NextStage;

        fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, k, Time.unscaledDeltaTime * 2f);
        fill.color = gc.StageIndex == 0 || next == null ? t.info
                   : next.locksBranch ? t.danger
                   : t.warning;

        string risk = AtRiskText(next, out bool somethingAtRisk);
        bool close = next != null && somethingAtRisk && next.at - k <= warnWithin;

        statusText.text = risk;
        statusText.color = close ? t.warning : t.textMuted;

        if (stageText != null) {
            stageText.text = string.Format(GameStrings.Current.pressureStageFormat, Mathf.Min(gc.StageIndex + 1, gc.pressureStages.Length), gc.pressureStages.Length);
        }

        if (warningIcon != null)
        {
            warningIcon.enabled = close;
            Color c = t.warning;
            c.a = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
            warningIcon.color = c;
        }
    }

    private string AtRiskText(PressureStage next, out bool atRisk)
    {
        GameStrings s = GameStrings.Current;
        atRisk = false;
        if (next == null) return s.nothingAtRisk;

        List<string> risks = pm.PreviewLosses(next.perksLost).Select(p => p.displayName).ToList();
        if (next.locksBranch && pm.NextBranchToLock != null)
            risks.Add(string.Format(s.branchAtRiskFormat, pm.NextBranchToLock.displayName));

        atRisk = risks.Count > 0;
        if (atRisk) return string.Format(s.atRiskFormat, string.Join(", ", risks));
        return next.locksBranch ? s.noBranchAtRisk : s.nothingAtRisk;
    }

    private void OnPressureAdded(float amount)
    {
        content.DOKill(true);
        content.DOShakeAnchorPos(0.3f, 6f, 20).SetUpdate(true);
        if (FloatingTextPool.Instance != null)
            FloatingTextPool.Instance.SpawnScreen($"+{amount:0.#}", UITheme.Current.danger,
                (Vector2)statusText.rectTransform.position, 0.8f);
    }

    private void OnPerkRevoked(PerkDefinition perk)
    {
        content.DOKill(true);
        content.DOPunchScale(Vector3.one * 0.12f, 0.35f, 1, 0f).SetUpdate(true);
        if (FloatingTextPool.Instance != null)
            FloatingTextPool.Instance.SpawnScreen($"-{perk.displayName}", UITheme.Current.danger,
                (Vector2)statusText.rectTransform.position, 1f);
    }

    private void OnBranchLocked(TowerDefinition tower)
    {
        content.DOKill(true);
        content.DOPunchScale(Vector3.one * 0.2f, 0.5f, 1, 0f).SetUpdate(true);
        content.DOShakeAnchorPos(0.5f, 12f, 25).SetUpdate(true);
        if (FloatingTextPool.Instance != null)
            FloatingTextPool.Instance.SpawnScreen(
                string.Format(GameStrings.Current.branchLockedFormat, tower.displayName),
                UITheme.Current.danger, (Vector2)statusText.rectTransform.position, 1.4f);
    }

    private (string, string, Color?) TooltipContent()
    {
        GameStrings s = GameStrings.Current;
        string body = string.Format(s.pressureTooltip, s.baseName);

        foreach (PressureStage stage in gc.pressureStages)
        {
            if (stage.perksLost > 0)
                body += "\n• " + string.Format(s.pressureStagePerksFormat, stage.at, stage.perksLost);
            if (stage.locksBranch)
                body += "\n• " + string.Format(s.pressureStageBranchFormat, stage.at);
        }

        body += $"\n\n{gc.Pressure:0.#} / {gc.pressureLimit:0.#}";
        body += "\n" + AtRiskText(gc.NextStage, out _);
        if (gc.Stats.perksLost > 0) body += "\n" + string.Format(s.takenSoFarFormat, gc.Stats.perksLost);
        if (pm.LockedCount > 0) body += "\n" + string.Format(s.branchesLockedFormat, pm.LockedCount);
        return (s.pressureLabel, body, UITheme.Current.danger);
    }
}
