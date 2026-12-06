using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Perk in the skill tree
public class SkillNode : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public RectTransform content;
    public Image fill;
    public Image ring;
    public Image glow;
    public Image selection;
    public IconSlot icon;
    public CanvasGroup iconGroup;
    public Image badge;
    public GameObject riskMark;
    public TextMeshProUGUI costText;

    [Header("Shapes & Icons")]
    public Sprite circle;
    public Sprite circleRing;
    public Sprite hex;
    public Sprite hexRing;
    public Sprite lockSprite;
    public Sprite checkSprite;
    public float tierScale = 1.25f;

    public TowerDefinition Tower { get; private set; }
    public int Index { get; private set; }
    public PerkDefinition Perk { get; private set; }
    public RectTransform Rect => (RectTransform)transform;

    private SkillTreeView view;
    private bool pulsing;

    public void Setup(SkillTreeView v, TowerDefinition tower, int index)
    {
        view = v;
        Tower = tower;
        Index = index;
        Perk = tower.perks[index];
        name = Perk.name;

        bool tier = Perk.unlocksTier > 0;
        fill.sprite = tier ? hex : circle;
        ring.sprite = selection.sprite = tier ? hexRing : circleRing;
        if (tier) Rect.localScale = Vector3.one * tierScale;
        icon.Show(Perk.image, Perk.displayName, UITheme.Current.textPrimary);
    }

    public void Refresh(bool selected, bool atRisk)
    {
        UITheme t = UITheme.Current;
        PerkManager pm = PerkManager.Instance;
        PerkState state = pm.GetState(Tower, Index);
        bool owned = state == PerkState.Owned;
        bool available = state == PerkState.Available;
        bool taken = !owned && pm.WasTaken(Perk);

        fill.color = owned ? Color.Lerp(t.panelInset, Tower.color, 0.55f)
                   : available ? t.panelRaised
                   : t.panelInset;
        ring.color = taken ? t.danger
                   : owned ? Tower.color
                   : available ? t.skillPoints
                   : t.panelBorder;
        iconGroup.alpha = owned || available ? 1f : state == PerkState.CantAfford ? 0.7f : 0.35f;

        bool locked = state == PerkState.Locked || state == PerkState.Revoked;
        badge.enabled = owned || locked;
        badge.sprite = owned ? checkSprite : lockSprite;
        badge.color = owned ? t.success : t.danger;

        costText.gameObject.SetActive(!owned && !locked);
        costText.text = Perk.cost.ToString();
        costText.color = available ? t.skillPoints : state == PerkState.CantAfford ? t.danger : t.textMuted;

        riskMark.SetActive(atRisk);
        selection.enabled = selected;
        selection.color = t.textPrimary;
        pulsing = available;
        if (glow != null) glow.enabled = available;
    }

    private void Update()
    {
        if (!pulsing || glow == null) return;
        Color c = UITheme.Current.skillPoints;
        c.a = 0.25f + 0.15f * Mathf.Sin(Time.unscaledTime * 4f);
        glow.color = c;
    }

    public void PlayBought()
    {
        content.DOKill(true);
        content.localScale = Vector3.one;
        content.DOPunchScale(Vector3.one * 0.25f, 0.3f, 1, 0f).SetUpdate(true).SetLink(gameObject);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;
        if (e.clickCount == 2) view.Buy(this);
        else view.Select(this);
    }

    public void OnPointerEnter(PointerEventData e) => ScaleTo(1.08f);
    public void OnPointerExit(PointerEventData e) => ScaleTo(1f);

    private void ScaleTo(float s)
    {
        content.DOKill(true);
        content.DOScale(s, 0.1f).SetUpdate(true).SetLink(gameObject);
    }
}
