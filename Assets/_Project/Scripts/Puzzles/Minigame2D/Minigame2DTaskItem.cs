using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Minigame2DTaskItem : MonoBehaviour, IMinigame2DInteractable
{
    [Header("Task Info (100% English)")]
    [SerializeField] private string taskDescription = "Pick up dirty clothes";
    [SerializeField] private string promptText = "[E] Clean up";
    [SerializeField] private bool isUnlockedAtStart = true;

    [Header("Visual Highlight")]
    [SerializeField] private SpriteRenderer itemSpriteRenderer;
    [SerializeField] private Color highlightColor = new Color(1f, 1f, 0.7f, 1f);

    [Header("Completion Behavior")]
    [Tooltip("Nếu tích chọn, vật phẩm sẽ biến mất sau khi tương tác (vd: dọn quần áo/rác).")]
    [SerializeField] private bool hideItemOnComplete = true;

    [Tooltip("Độ lệch vị trí khi hoàn thành (dùng cho Gương 2D dịch sang một bên để lộ Két sắt).")]
    [SerializeField] private Vector3 positionOffsetOnComplete = Vector3.zero;

    [Tooltip("Object ẩn sẽ hiện ra sau khi hoàn thành task này (vd: Icon Két sắt 2D sau gương).")]
    [SerializeField] private GameObject objectToRevealOnComplete;

    [Header("Feedback (Audio & Optional Monologue)")]
    [SerializeField] private AudioSource interactAudio;
    [SerializeField] private DialogueData dialogueOnComplete;

    private bool isCompleted;
    private bool isUnlocked;
    private Vector3 initialLocalPosition;
    private Color initialColor = Color.white;

    public string TaskDescription => taskDescription;
    public bool IsCompleted => isCompleted;
    public bool IsUnlocked => isUnlocked;

    public string PromptText => CanInteract ? promptText : string.Empty;
    public bool CanInteract => isUnlocked && !isCompleted;

    // Sự kiện phát ra khi người chơi hoàn thành việc tương tác với đồ vật 2D này.

    public event Action<Minigame2DTaskItem> OnTaskCompleted;

    private Collider2D col;

    private void Awake()
    {
        // TODO:
        initialLocalPosition = transform.localPosition;
        col = GetComponent<Collider2D>();

        if (itemSpriteRenderer != null)
            initialColor = itemSpriteRenderer.color;
        ResetTask();
    }

    // Mở khóa nhiệm vụ này (ví dụ: sau khi làm xong 2 việc vặt thì mở khóa nhiệm vụ Kiểm tra gương Toilet).
    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
    }

    public void SetHighlight(bool isHighlighted)
    {
        if (itemSpriteRenderer != null)
            itemSpriteRenderer.color = isHighlighted ? highlightColor : initialColor;
    }

    public void Interact2D(Minigame2DPlayer player2D)
    {
        if (!CanInteract)
            return;

        isCompleted = true;
        col.enabled = false;
        SetHighlight(false);
        transform.localPosition = initialLocalPosition + positionOffsetOnComplete;
        if (hideItemOnComplete == true && itemSpriteRenderer != null) itemSpriteRenderer.enabled = false;
        if (objectToRevealOnComplete) objectToRevealOnComplete.SetActive(true);
        if (interactAudio != null) interactAudio.Play();
        if (dialogueOnComplete != null) StoryEventBus.Instance.RequestDialogue(dialogueOnComplete);
        OnTaskCompleted?.Invoke(this);
    }

    // Đưa vật phẩm 2D về lại trạng thái ban đầu.
    public void ResetTask()
    {
        isCompleted = false;
        col.enabled = true;
        isUnlocked = isUnlockedAtStart;
        transform.localPosition = initialLocalPosition;
        if (itemSpriteRenderer != null)
        {
            itemSpriteRenderer.enabled = true;
            itemSpriteRenderer.color = initialColor;
        }

        if (objectToRevealOnComplete != null) objectToRevealOnComplete.SetActive(false);
    }
}
