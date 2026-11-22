using UnityEngine;
using UnityEngine.EventSystems;

public class UIMenuMover : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    [SerializeField] private GameObject arrow;

    private void Awake()
    {
        arrow.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        arrow.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        arrow.SetActive(false);
    }
}
