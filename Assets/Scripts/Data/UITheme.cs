using TMPro;
using UnityEngine;

// Shared colours and fonts
[CreateAssetMenu(menuName = "Game/UI Theme")]
public class UITheme : ScriptableObject
{
    private static UITheme current;
    public static UITheme Current
    {
        get
        {
            if (current == null) current = Resources.Load<UITheme>("UITheme");
            if (current == null)
            {
                current = CreateInstance<UITheme>();
                Debug.LogWarning("UITheme: no Assets/Resources/UITheme.asset found, using defaults.");
            }
            return current;
        }
    }

    [Header("Fonts")]
    [Tooltip("Headings, numbers, buttons (Silkscreen Bold).")]
    public TMP_FontAsset displayFont;
    [Tooltip("Descriptions and longer text (Pixelify Sans).")]
    public TMP_FontAsset bodyFont;

    [Header("Surfaces")]
    public Color panel = new Color(0.141f, 0.063f, 0.376f, 0.96f);
    public Color panelRaised = new Color(0.227f, 0.102f, 0.541f, 1f);
    public Color panelInset = new Color(0.071f, 0.020f, 0.180f, 1f);
    public Color panelBorder = new Color(0.420f, 0.184f, 0.839f, 1f);
    public Color scrim = new Color(0.039f, 0.008f, 0.125f, 0.72f);

    [Header("Text")]
    public Color textPrimary = new Color(1f, 1f, 1f, 1f);
    public Color textLabel = new Color(0.851f, 0.769f, 1f, 1f);
    public Color textMuted = new Color(0.663f, 0.576f, 0.839f, 1f);
    public Color textOnGold = new Color(0.165f, 0.086f, 0f, 1f);

    [Header("Semantic")]
    public Color skillPoints = new Color(1f, 0.788f, 0.302f, 1f);
    public Color danger = new Color(1f, 0.302f, 0.494f, 1f);
    public Color warning = new Color(1f, 0.702f, 0.361f, 1f);
    public Color success = new Color(0.490f, 1f, 0.659f, 1f);
    public Color info = new Color(0.498f, 0.839f, 1f, 1f);
    public Color disabled = new Color(0.227f, 0.165f, 0.400f, 1f);

    [Header("Towers")]
    public Color bonus = new Color(0.490f, 1f, 0.659f, 1f);
    public Color validPlacement = new Color(0.498f, 0.839f, 1f, 0.9f);
    public Color invalidPlacement = new Color(1f, 0.302f, 0.494f, 0.9f);
    public Color selectedRange = new Color(1f, 0.788f, 0.302f, 0.3f);
    public Color hoverRange = new Color(1f, 1f, 1f, 0.2f);
    public Color neighbourRange = new Color(1f, 1f, 1f, 0.08f);
    public Color noBuild = new Color(1f, 0.302f, 0.494f, 0.35f);

    public Color MessageColor(MessageType type) => type switch
    {
        MessageType.Success => success,
        MessageType.Warning => warning,
        MessageType.Danger => danger,
        _ => info,
    };

    public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
}
