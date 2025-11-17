using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PerkUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image image;

    public Perk Perk {  get; private set; }

    private bool _isHovered;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;

        var cursorPosition = eventData.position;

        if(Perk != null)
        {
            PerkTooltipSystem.Instance.ShowTooltip(Perk, cursorPosition);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        PerkTooltipSystem.Instance.HideTooltip();
    }

    public void Setup(Perk perk)
    {
        Perk = perk;
        image.sprite = perk.Image; 
    }
}
