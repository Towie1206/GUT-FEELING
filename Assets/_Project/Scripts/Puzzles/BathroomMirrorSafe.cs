using System.Collections;
using UnityEngine;

public class BathroomMirrorSafe : MonoBehaviour, IInteractable
{
    // Vai trò (SRP): Chỉ quản lý cánh gương phòng tắm mở bản lề (Mirror_Door_Pivot) che két sắt âm tường.
    // Yêu cầu:
    // - Cho phép Player ngắm và tương tác (nhớ chọn đúng Interface).
    // - Trước khi có cờ mở khóa từ minigame 2D (StoryFlag.BathroomSafeRevealed): chỉ hiển thị prompt kiểm tra gương bình thường và bắn độc thoại.
    // - Sau khi đã có cờ: cho phép mở cánh gương xoay bản lề mượt mà quanh trục Y (góc khoảng -105 độ) kèm âm thanh, sau đó không tương tác lại nữa.
    // - Xử lý chống việc Player raycast xuyên gương bấm vào két sắt khi gương chưa mở.

    [SerializeField] private Transform mirrorDoorTransform;
    [SerializeField] private RotationAxis rotationAxis = RotationAxis.Y;
    [SerializeField] private float openAngle = -115f;
    [SerializeField] private float openSpeed = 3f;
    [SerializeField] private AudioSource mirrorDoorAudio;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Coroutine currentCoroutine;
    private Collider mirrorDoorCollider;

    public string InteractionPrompt => isOpen ? string.Empty : "Check Mirror";

    private void Awake()
    {
        mirrorDoorCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        closedRotation = mirrorDoorTransform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }

    public void Interact(Player player)
    {
        if (isOpen == true || !StoryEventBus.Instance.HasFlag(StoryFlag.BathroomSafeRevealed))
            return;

        isOpen = !isOpen;
        Quaternion target = isOpen ? openRotation : closedRotation;
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(RotateMirrorDoorRoutine(target));
    }

    private IEnumerator RotateMirrorDoorRoutine(Quaternion target)
    {
        if (mirrorDoorAudio != null)
            mirrorDoorAudio.Play();
        Quaternion startRotation = mirrorDoorTransform.localRotation;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;
            mirrorDoorTransform.localRotation = Quaternion.Slerp(startRotation, target, t);
            yield return null;
        }
        mirrorDoorTransform.localRotation = target; // Đảm bảo gương khép kín 100% không bị khe hở
        mirrorDoorCollider.enabled = false;
    }
}
