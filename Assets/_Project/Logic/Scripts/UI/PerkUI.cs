using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PerkUI : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TooltipTrigger trigger;

    public Perk Perk {  get; private set; }

    public void Setup(Perk perk)
    {
        Perk = perk;
        image.sprite = perk.Image;
        trigger.Init(perk.Description, perk.Name);
    }
}
