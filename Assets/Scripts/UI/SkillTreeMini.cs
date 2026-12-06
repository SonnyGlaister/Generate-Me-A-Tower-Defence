using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Mini abstract version of skill tree in the corner
public class SkillTreeMini : MonoBehaviour
{
    public Transform rowsParent;
    public SkillTreeMiniRow rowTemplate;
    public Button openButton;
    public GameObject badgeGold;
    public TextMeshProUGUI badgeText;

    private readonly List<SkillTreeMiniRow> rows = new();
    private GameController gc;
    private PerkManager pm;
    private int shownCount = -1;
    private bool dirty = true;

    private void Start()
    {
        gc = GameController.Instance;
        pm = PerkManager.Instance;

        openButton.onClick.AddListener(SkillTreeMenu.Instance.Open);
        rowTemplate.gameObject.SetActive(false);

        foreach (TowerDefinition tower in pm.Branches)
        {
            if (tower == null || tower.perks.Length == 0) continue;
            SkillTreeMiniRow row = Instantiate(rowTemplate, rowsParent);
            row.gameObject.SetActive(true);
            row.Setup(tower);
            rows.Add(row);
        }

        pm.StateChanged += MarkDirty;
        pm.BranchLocked += OnBranchLocked;
        gc.PressureAdded += OnPressure;
        gc.PressureReset += MarkDirty;
    }

    private void OnDestroy()
    {
        if (pm != null)
        {
            pm.StateChanged -= MarkDirty;
            pm.BranchLocked -= OnBranchLocked;
        }
        if (gc != null)
        {
            gc.PressureAdded -= OnPressure;
            gc.PressureReset -= MarkDirty;
        }
    }

    private void MarkDirty() => dirty = true;
    private void OnPressure(float _) => dirty = true;
    private void OnBranchLocked(TowerDefinition _) => dirty = true;

    private void LateUpdate()
    {
        openButton.interactable = gc.HasGameStarted && !gc.IsGameOver;

        if (!dirty) return;
        dirty = false;

        PressureStage next = gc.NextStage;
        TowerDefinition lockNext = next != null && next.locksBranch ? pm.NextBranchToLock : null;

        int count = 0;
        foreach (SkillTreeMiniRow row in rows) count += row.Refresh(row.Tower == lockNext);

        badgeGold.SetActive(count > 0);
        badgeText.text = count.ToString();
        badgeText.color = count > 0 ? UITheme.Current.textOnGold : UITheme.Current.textMuted;
        if (shownCount >= 0 && count > shownCount)
        {
            openButton.transform.DOKill(true);
            openButton.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 1, 0f).SetUpdate(true).SetLink(gameObject);
        }
        shownCount = count;
    }
}
