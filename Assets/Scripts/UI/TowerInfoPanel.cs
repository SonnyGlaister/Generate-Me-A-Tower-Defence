using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Tier, stats, targeting, sell
public class TowerInfoPanel : MonoBehaviour
{
    public RectTransform panel;
    public CanvasGroup group;
    public IconSlot icon;
    [Tooltip("Optional hex behind the icon, tinted with the tower's colour.")]
    public Image iconBackground;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI tierText;
    public TextMeshProUGUI statsText;
    public TMP_Dropdown targetingDropdown;
    public Button sellButton;
    public TextMeshProUGUI sellLabel;
    public Button closeButton;
    [Tooltip("On: floats beside the tower. Off: stays where placed in the prefab.")]
    public bool followTower = true;
    [Tooltip("Assign HUD/Playfield so the card stays inside the frame window.")]
    public RectTransform bounds;
    public float screenGap = 70f;
    public float fadeTime = 0.12f;
    public float sellConfirmSeconds = 2f;

    private TowerController tower;
    private Camera cam;
    private float confirmUntil;
    private bool shown = true;
    private readonly Vector3[] corners = new Vector3[4];

    private void Start()
    {
        cam = Camera.main;

        targetingDropdown.ClearOptions();
        targetingDropdown.AddOptions(new List<string>(Enum.GetNames(typeof(TargetMode))));
        targetingDropdown.onValueChanged.AddListener(i =>
        {
            if (tower != null) tower.targetMode = (TargetMode)i;
        });

        sellButton.onClick.AddListener(OnSellClicked);
        closeButton.onClick.AddListener(() => TowerSelection.Instance.Deselect());
        group.alpha = 0f;
        SetVisible(false);
    }

    private void LateUpdate()
    {
        TowerController current = TowerSelection.Instance != null ? TowerSelection.Instance.Selected : null;
        if (current != tower) Bind(current);

        if (tower == null)
        {
            SetVisible(false);
            return;
        }
        Refresh();
        if (followTower) Position();
    }

    private void Bind(TowerController t)
    {
        tower = t;
        confirmUntil = 0f;
        targetingDropdown.Hide();
        SetVisible(t != null);
        if (t == null) return;

        targetingDropdown.SetValueWithoutNotify((int)t.targetMode);
        panel.DOKill(true);
        panel.DOPunchScale(Vector3.one * 0.04f, 0.18f, 1, 0f).SetUpdate(true);
    }

    private void Refresh()
    {
        GameStrings s = GameStrings.Current;
        TowerTier data = tower.TierData;
        Color color = tower.Definition.color;

        icon.Show(data.icon, data.name, Color.white);
        if (iconBackground != null) iconBackground.color = color;
        nameText.text = data.name;
        if (tierText != null)
        {
            tierText.text = $"{tower.Definition.displayName}  ·  {string.Format(s.tierFormat, tower.Tier)}";
            tierText.color = color;
        }
        statsText.text = tower.StatsText();

        bool usesTargeting = tower.Attack == null || tower.Attack.UsesTargeting;
        if (targetingDropdown.gameObject.activeSelf != usesTargeting)
            targetingDropdown.gameObject.SetActive(usesTargeting);

        bool confirming = Time.unscaledTime < confirmUntil;
        sellLabel.text = string.Format(confirming ? s.sellConfirmFormat : s.sellFormat, tower.SellValue);
    }

    private void OnSellClicked()
    {
        if (tower == null) return;
        if (Time.unscaledTime < confirmUntil) tower.Sell();
        else confirmUntil = Time.unscaledTime + sellConfirmSeconds;
    }

    private void Position()
    {
        Vector3 screen = cam.WorldToScreenPoint(tower.transform.position);
        if (screen.z < 0f) return;

        Rect area = new Rect(0f, 0f, Screen.width, Screen.height);
        if (bounds != null)
        {
            bounds.GetWorldCorners(corners);
            area = Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        float scale = panel.lossyScale.x;
        Vector2 size = panel.rect.size * scale;
        float gap = screenGap * scale;

        float left = screen.x + gap;
        if (left + size.x > area.xMax) left = screen.x - gap - size.x;
        left = Mathf.Clamp(left, area.xMin, Mathf.Max(area.xMin, area.xMax - size.x));
        float bottom = Mathf.Clamp(screen.y - size.y * 0.5f, area.yMin, Mathf.Max(area.yMin, area.yMax - size.y));

        panel.position = new Vector3(left + size.x * panel.pivot.x, bottom + size.y * panel.pivot.y, panel.position.z);
    }

    private void SetVisible(bool v)
    {
        if (v == shown) return;
        shown = v;
        group.blocksRaycasts = v;
        group.interactable = v;
        group.DOKill();
        group.DOFade(v ? 1f : 0f, fadeTime).SetUpdate(true);
    }
}
