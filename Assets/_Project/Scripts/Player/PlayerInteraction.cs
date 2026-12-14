using System;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayer;

    [Header("Crosshair UI")]
    [SerializeField] private GameObject activeCrosshair;

    public event Action<string> OnHoldStarted;
    public event Action<float> OnHoldProgressChanged;
    public event Action OnHoldEnded;

    public event Action<string> OnInteractableFound;
    public event Action OnInteractableLost;

    public event Action<bool> OnInteractionStateChanged; // true = đang bật FPS, false = đang khóaaaaaa

    private IInteractable currentInteractable;
    private IHoldInteractable currentHoldInteractable;
    private Collider lastHitCollider;
    private string lastPrompt;

    private bool isHolding;
    private float currentHoldTimer;
    private bool isWorldHold;

    private void Awake()
    {

    }

    private void Start()
    {
        activeCrosshair.SetActive(false);
    }

    private void OnEnable()
    {
        OnInteractionStateChanged?.Invoke(true);
    }
    private void OnDisable()
    {
        ClearInteraction();
        OnInteractionStateChanged?.Invoke(false);
    }

    private void Update()
    {
        CheckInteraction();
    }

    private void CheckInteraction()
    {
        // tạo tia chiếu từ vị trí của camera người chơi theo hướng nhìn của camera
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        // 2. Bắn Raycast kiểm tra mỗi frame
        if (Physics.Raycast(ray, out RaycastHit hitInfo, interactDistance, interactableLayer))
        {
            if (hitInfo.collider != lastHitCollider)
            {
                lastHitCollider = hitInfo.collider;

                IInteractable interactable = hitInfo.collider.GetComponent<IInteractable>() ?? hitInfo.collider.GetComponentInParent<IInteractable>();
                IHoldInteractable holdInteractable = hitInfo.collider.GetComponent<IHoldInteractable>() ?? hitInfo.collider.GetComponentInParent<IHoldInteractable>();

                if (isHolding && isWorldHold && currentHoldInteractable != holdInteractable)
                    CancelHold();

                currentInteractable = interactable;

                if (!isHolding || isWorldHold)
                    currentHoldInteractable = holdInteractable;
            }

            if (currentInteractable != null || currentHoldInteractable != null)
            {
                string prompt = currentInteractable != null ? currentInteractable.InteractionPrompt : (currentHoldInteractable != null ? currentHoldInteractable.ActionPrompt : string.Empty);

                if (prompt != lastPrompt)
                {
                    lastPrompt = prompt;
                    if (!string.IsNullOrEmpty(prompt))
                        OnInteractableFound?.Invoke(prompt);
                    else
                        OnInteractableLost?.Invoke();
                }

                if (activeCrosshair != null)
                    activeCrosshair.SetActive(true);
            }
            else
            {
                ClearInteraction();
            }
        }
        else
        {
            ClearInteraction();
        }
    }

    private void ClearInteraction()
    {
        if (isHolding && isWorldHold) // CHỈ TỰ HỦY NẾU ĐANG LÀ WORLD HOLD (NHÌN ĐỒ NGOÀI PHÒNG):
            CancelHold();

        currentInteractable = null;

        if (!isHolding || isWorldHold)     // Đang giữ đồ trên tay thì KHÔNG ĐƯỢC XÓA currentHoldInteractable:
            currentHoldInteractable = null;

        lastHitCollider = null;
        lastPrompt = null;
        OnInteractableLost?.Invoke();
        if (activeCrosshair != null)
            activeCrosshair.SetActive(false);
    }

    public void TryToInteract(Player player)
    {
        currentInteractable?.Interact(player);
    }

    // 1. Khi bấm [E] (Tự lấy đồ trước mặt tia Raycast):
    public void StartHoldWorld()
    {
        if (currentHoldInteractable == null || !currentHoldInteractable.CanHold || isHolding) return;

        isWorldHold = true;
        isHolding = true;
        currentHoldTimer = 0f;
        currentHoldInteractable.OnHoldStart();
        OnHoldStarted?.Invoke(currentHoldInteractable.ActionPrompt);
    }

    // 2. Khi bấm [R] (Tự lấy đồ đang cầm trên tay của Player):
    public bool StartHoldHand(Player player)
    {
        // Tự thò tay vào PlayerHand lấy đồ, em không cần truyền cái gì từ ngoài vào!
        if (player.hand.CurrentItemHold is IHoldInteractable handItem)
        {
            if (!handItem.CanHold || isHolding) return false;

            isWorldHold = false;
            currentHoldInteractable = handItem;
            isHolding = true;
            currentHoldTimer = 0f;
            handItem.OnHoldStart();
            OnHoldStarted?.Invoke(handItem.ActionPrompt);
            return true;
        }
        return false;
    }

    public void UpdateHold(Player player)
    {
        if (isHolding)
        {
            // NẾU MÓN ĐỒ ĐÃ BỊ HỦY QUYỀN GIỮ (Ví dụ mì bị đổi sang HalfEaten -> CanHold thành false):
            if (currentHoldInteractable == null || !currentHoldInteractable.CanHold)
            {
                CancelHold(); // Tự động ngắt thanh tiến trình ngay lập tức!
                return;
            }
            currentHoldTimer += Time.deltaTime;
            float t = currentHoldTimer / currentHoldInteractable.HoldDuration;
            currentHoldInteractable.OnHoldProgress(t); // phát cho item biết tiến trình giữ đã thay đổi
            OnHoldProgressChanged?.Invoke(t); // phát cho ui rằng tiến trình giữ đã thay đổi để cập nhật UI

            if (t >= 1f)
            {
                isHolding = false;
                currentHoldTimer = 0f;
                OnHoldEnded?.Invoke();
                currentHoldInteractable.OnHoldComplete(player);
            }
        }
    }

    public void CancelHold()
    {
        if (!isHolding) return;

        currentHoldInteractable?.OnHoldCancel();
        isHolding = false;
        currentHoldTimer = 0f;
        OnHoldEnded?.Invoke();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * interactDistance);
    }
}
