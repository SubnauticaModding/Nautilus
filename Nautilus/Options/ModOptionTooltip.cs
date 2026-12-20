using UnityEngine;
using UnityEngine.UI;

namespace Nautilus.Options;

internal class ModOptionTooltip : MonoBehaviour, ITooltip
{
    /// <summary> A language key or plain text, translated when the tooltip is shown </summary>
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