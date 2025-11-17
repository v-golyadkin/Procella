using System;
using UnityEngine;

public class PerkTooltipSystem : Singleton<PerkTooltipSystem>
{
    [SerializeField] private PerkTooltipUI tooltipPrefab;
    [SerializeField] private Canvas parentCanvas;
    [SerializeField] private RectTransform parentRectTransform;
    [SerializeField] private Vector2 offset = new Vector2(20, -20);

    private PerkTooltipUI _currentTooltip;
    private Perk _currentPerk;

    public void ShowTooltip(Perk perk, Vector3 position)
    {
        if(_currentTooltip != null)
        {
            HideTooltip();
        }

        _currentPerk = perk;
        _currentTooltip = Instantiate(tooltipPrefab, parentRectTransform.transform);

        _currentTooltip.Setup(
            _currentPerk.Name,
            _currentPerk.Description
            );

        SetPositionTooltip(position);
    }

    public void HideTooltip()
    {
        if(_currentTooltip != null)
        {
            Destroy(_currentTooltip.gameObject);
            _currentTooltip = null;
            _currentPerk = null;
        }
    }

    private void SetPositionTooltip(Vector3 targetPosition)
    {
        if(_currentTooltip == null)
        {
            return;
        }

        RectTransform tooltipTransform = _currentTooltip.GetComponent<RectTransform>();

        tooltipTransform.pivot = new Vector2(0, 1);

        tooltipTransform.position = targetPosition + (Vector3)offset;
    }

    private void ClampToScreen(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        RectTransform canvasRect = parentCanvas.GetComponent<RectTransform>();
        Vector3[] canvasCorner = new Vector3[4];
        canvasRect.GetWorldCorners(canvasCorner);

        //Check right border
        if (corners[2].x > canvasCorner[2].x)
        {
            float overflow = corners[2].x - canvasCorner[2].x;
            rectTransform.position -= new Vector3(overflow, 0, 0);
        }

        //Check left border
        if (corners[0].x < canvasCorner[0].x)
        {
            float overflow = canvasCorner[0].x - corners[0].x;
            rectTransform.position += new Vector3(overflow, 0, 0);
        }

        //Check bottom border
        if (corners[0].y < canvasCorner[0].y)
        {
            float overflow = canvasCorner[0].y - corners[0].y;
            rectTransform.position += new Vector3(0, overflow, 0);
        }
    }
}
