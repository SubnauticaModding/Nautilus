using UnityEngine;
using UnityEngine.UI;

namespace Nautilus.Options;

internal class ModOptionTooltip : MonoBehaviour, ITooltip
{
    /// <summary>A language key or plain text. It is translated each time the tooltip is shown, so it follows language
    /// changes; plain text passes through <see cref="Language.Get(string)"/> unchanged.</summary>
    public string Tooltip;

    void Awake()
    {
        Destroy(GetComponent<LayoutElement>());
    }

    public bool showTooltipOnDrag => true;

    public void GetTooltip(TooltipData tooltip)
    {
        tooltip.prefix.Append(Language.main.Get(Tooltip));
    }
}