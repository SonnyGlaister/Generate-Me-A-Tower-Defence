using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows a sprite (or initials when the icon isn't assigned yet, good while we have a bunch of icons as a WIP)
public class IconSlot : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI initials;

    public void Show(Sprite sprite, string label, Color fallback)
    {
        bool has = sprite != null;
        icon.enabled = has;
        icon.sprite = sprite;
        initials.gameObject.SetActive(!has);
        if (has) return;

        initials.text = Initials(label);
        initials.color = fallback;
    }

    private static string Initials(string label)
    {
        if (string.IsNullOrWhiteSpace(label)) return "?";
        string[] words = label.Trim().Split(' ');
        string first = words[0].Substring(0, 1);
        return (words.Length > 1 && words[1].Length > 0 ? first + words[1].Substring(0, 1) : first).ToUpperInvariant();
    }
}
