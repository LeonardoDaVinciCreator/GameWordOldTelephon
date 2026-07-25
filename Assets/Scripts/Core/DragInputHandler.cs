using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using Core;

public class DragInputHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Настройки")]
    [SerializeField] private RotationController rotationController;
    [SerializeField] private float dragSensitivity = 0.5f;
    [SerializeField] private float scrollSensitivity = 15f;

    private bool isDragging = false;

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        rotationController.BeginDrag();
        rotationController.GetComponent<RectTransform>().DOKill();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        float deltaX = eventData.delta.x;
        rotationController.Rotate(deltaX, dragSensitivity);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isDragging)
        {
            rotationController.SnapToNearestLetter();
            isDragging = false;
        }
    }
    
}