#pragma warning disable CS0414, CS0649
using System.Collections;
using UnityEngine;

/// <summary>
/// Tấm gương phòng tắm và Chiếc Két Sắt Âm Tường Bí Mật (Tuần 17 - 18).
/// Sau khi người chơi phát hiện bí mật trong minigame 2D RoomEscape.exe (StoryFlag.BathroomSafeRevealed),
/// người chơi có thể đẩy tấm gương thật trong Toilet sang bên và mở két sắt lấy:
/// - Chìa khóa khắc chữ "Tủ áo"
/// - CMND bị gạch chéo mặt của người thuê trước (chứa ngày sinh làm mật khẩu iPhone)
/// - Chiếc điện thoại iPhone cũ bị sập nguồn
/// </summary>
public class BathroomMirrorSafe : BasePuzzle, IInteractable
{
    [Header("Mirror Slide Settings")]
    [SerializeField] private Transform mirrorTransform;
    [SerializeField] private Vector3 mirrorSlideOffset = new Vector3(0.65f, 0f, 0f);
    [SerializeField] private float slideSpeed = 2.0f;
    [SerializeField] private AudioSource mirrorSlideAudio;

    [Header("Safe Door & Contents (Or Delegated SafeKeypadPuzzle)")]
    [SerializeField] private SafeKeypadPuzzle linkedSafePuzzle;
    [SerializeField] private Transform safeDoorTransform;
    [SerializeField] private float safeDoorOpenAngle = -95f;
    [SerializeField] private AudioSource safeUnlockAudio;
    [SerializeField] private GameObject[] itemsInsideSafe; // Chìa khóa tủ áo, CMND cũ, iPhone cạn pin

    [Header("Story Prerequisites & Feedback")]
    [SerializeField] private StoryFlag requiredDiscoveryFlag = StoryFlag.BathroomSafeRevealed;
    [SerializeField] private DialogueData normalMirrorDialogue;

    private bool isMirrorSlidAside;

    public bool IsMirrorSlidAside => isMirrorSlidAside;

    public string InteractionPrompt
    {
        get
        {
            // TODO:
            // 1. If safe is already solved/opened (IsSolved) -> return string.Empty
            // 2. If secret not yet discovered via PC minigame (!StoryEventBus.Instance.HasFlag(requiredDiscoveryFlag)) -> "[E] Inspect bathroom mirror"
            // 3. If discovered but mirror not slid aside (!isMirrorSlidAside) -> "[E] Slide mirror aside"
            // 4. If mirror slid aside and safe revealed -> "[E] Open wall safe"
            if (IsSolved) return string.Empty;
            if (!isMirrorSlidAside) return "[E] Inspect bathroom mirror";
            return "[E] Open wall safe";
        }
    }

    public void Interact(Player player)
    {
        // TODO:
        // 1. If IsSolved == true then return
        // 2. Check if requiredDiscoveryFlag is missing:
        //    - Play monologue normalMirrorDialogue ("Just a dusty bathroom mirror... nothing unusual.") and return
        // 3. If flag is set but mirror not slid aside (!isMirrorSlidAside):
        //    - Set isMirrorSlidAside = true
        //    - Run Coroutine to slide mirrorTransform by mirrorSlideOffset to reveal the secret wall safe!
        //    - (Optional SRP): If linkedSafePuzzle is attached -> Enable its collider and CompletePuzzle()
        //    - return;
        // 4. If mirror already slid aside -> Call EvaluatePuzzle() to unlock safe door (or delegate to linkedSafePuzzle.Interact(player))
    }

    public override void EvaluatePuzzle()
    {
        // TODO:
        // 1. Xoay mở cửa két sắt (safeDoorTransform) theo góc safeDoorOpenAngle, phát âm thanh safeUnlockAudio
        // 2. Bật SetActive(true) cho các vật phẩm bên trong (itemsInsideSafe: Chìa khóa tủ áo, CMND, iPhone cũ)
        // 3. Gọi CompletePuzzle() (Tự động bật cờ StoryFlag.BathroomSafeOpened và bắn độc thoại)
    }

    public override void ResetPuzzle()
    {
        // TODO:
        // Đưa gương và cửa két sắt về vị trí đóng ban đầu
    }
}
