using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string header;
    [SerializeField] private string content;

    private Tween delay;

    public void Init(string content, string header = " ")
    {
        this.header = header;
        this.content = content;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        delay = DOVirtual.DelayedCall(0.5f, () =>
        {
            TooltipSystem.Instance.Show(content, header);
        });      
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        delay.Kill();
        TooltipSystem.Instance.Hide();
    }

    private void OnDestroy()
    {
        delay.Kill();
    }
}
