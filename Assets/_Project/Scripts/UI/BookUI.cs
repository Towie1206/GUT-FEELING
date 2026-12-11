using System;
using System.Collections;
using TMPro;
using UnityEngine;

[Serializable]
public class NotebookPage
{
    public RectTransform pageTransform;
    [TextArea(3, 10)]
    public string contentF;
    [TextArea(3, 10)]
    public string contentB;
    public TMP_Text contentTextF;
    public TMP_Text contentTextB;

}

public class BookUI : MonoBehaviour
{
    [SerializeField] private GameObject bookPanel;
    [SerializeField] private BookInteract bookInteract;
    [SerializeField] private UISwipeDetector swipeDetector;
    [SerializeField] private NotebookPage[] pages;
    [SerializeField] private float turnDuration = .75f;

    private int currentpage = 0;
    private bool isTurningPage = false;




    private void OnEnable()
    {
        if (bookInteract != null)
            bookInteract.OnInteract += HandleBookInteraction;
        swipeDetector.OnSwipeLeft += NextPage;
        swipeDetector.OnSwipeRight += PrevPage;
    }

    private void OnDisable()
    {
        if (bookInteract != null)
            bookInteract.OnInteract -= HandleBookInteraction;
        swipeDetector.OnSwipeLeft -= NextPage;
        swipeDetector.OnSwipeRight -= PrevPage;
    }

    private void Awake()
    {
        bookPanel.SetActive(false);
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].contentTextF.text = pages[i].contentF;
            pages[i].contentTextB.text = pages[i].contentB;
            pages[i].contentTextB.gameObject.SetActive(false);
        }
    }

    public void NextPage()
    {
        if (currentpage >= pages.Length || isTurningPage) return;
        StartCoroutine(TurnLeft());
    }
    public void PrevPage()
    {
        if (currentpage <= 0 || isTurningPage) return;
        StartCoroutine(TurnRight());
    }

    private IEnumerator TurnLeft()
    {
        isTurningPage = true;
        float elapsedTime = 0f;
        bool hasSwapped = false;
        pages[currentpage].pageTransform.SetAsLastSibling(); // đưa object đó xuống cuối danh sách con để nó luôn được vẽ nổi lên trên cùng
        while (elapsedTime < turnDuration)
        {
            float t = elapsedTime / turnDuration;
            pages[currentpage].pageTransform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, 180f, t), 0f);
            if (t >= 0.5f && !hasSwapped)
            {
                pages[currentpage].contentTextF.gameObject.SetActive(false);
                pages[currentpage].contentTextB.gameObject.SetActive(true);
                hasSwapped = true;
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        pages[currentpage].pageTransform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        currentpage++;
        isTurningPage = false;
    }
    private IEnumerator TurnRight()
    {
        isTurningPage = true;
        float elapsedTime = 0f;
        bool hasSwapped = false;
        pages[currentpage -1].pageTransform.SetAsLastSibling(); // đưa object đó xuống cuối danh sách con để nó luôn được vẽ nổi lên trên cùng
        while (elapsedTime < turnDuration)
        {
            float t = elapsedTime / turnDuration;
            pages[currentpage -1].pageTransform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(180f, 0f, t), 0f);
            if (t >= 0.5f && !hasSwapped)
            {
                pages[currentpage -1].contentTextF.gameObject.SetActive(true);
                pages[currentpage -1].contentTextB.gameObject.SetActive(false);
                hasSwapped = true;
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        pages[currentpage -1].pageTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        currentpage--;
        isTurningPage = false;
    }

    private void HandleBookInteraction(bool isOpen)
    {
        bookPanel.SetActive(isOpen);
    }

}
