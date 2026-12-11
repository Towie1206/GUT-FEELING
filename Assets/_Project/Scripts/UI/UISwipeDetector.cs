using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISwipeDetector : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private float startX;
    private float endX;
    [SerializeField] private float dragThreshold = 50f; // Minimum distance to consider as a swipe   
    public event Action OnSwipeLeft;
    public event Action OnSwipeRight;

    public void OnDrag(PointerEventData eventData) // chạy liên tục khi kéo
    {
        //không cần làm gì nhưng bắt buộc phải có mới chạy được OnBeginDrag và OnEndDrag
    }

    public void OnBeginDrag(PointerEventData eventData) // 1 time when drag start, not continous
    {
        startX = eventData.position.x;
    }

    public void OnEndDrag(PointerEventData eventData) // 1 time when drag end, not continous
    {
        endX = eventData.position.x - startX;

        if (endX < -dragThreshold)
        {
            OnSwipeLeft?.Invoke();
        }

        if (endX > dragThreshold)
        {
            OnSwipeRight?.Invoke();
        }
    }
}
