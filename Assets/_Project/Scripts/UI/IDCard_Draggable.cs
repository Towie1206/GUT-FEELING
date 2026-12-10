using UnityEngine;
using UnityEngine.EventSystems;

public class IDCard_Draggable : MonoBehaviour, IDragHandler
{
    private RectTransform draggableRectTransform;
    private Canvas canvas;
    [SerializeField] private float speed = 10f;
    Vector2 minY, maxY;
    private void Awake()
    {
        draggableRectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        minY = draggableRectTransform.anchoredPosition;
        maxY = new Vector2(draggableRectTransform.anchoredPosition.x, draggableRectTransform.anchoredPosition.y + 230f); // Adjust the y value as needed
    }
    public void OnDrag(PointerEventData eventData) // bản thân nó đã là vòng lập
    {
        Vector2 current = draggableRectTransform.anchoredPosition;
        // eventData.delta là khoảng cách di chuyển của chuột trong frame hiện tại
        Vector2 target = current + eventData.delta / canvas.scaleFactor; // Chia cho scaleFactor để đảm bảo di chuyển đúng với tỷ lệ của Canvas

        target.y = Mathf.Clamp(target.y, minY.y, maxY.y);
        target.x = current.x;
        draggableRectTransform.anchoredPosition = target;
    }
}
