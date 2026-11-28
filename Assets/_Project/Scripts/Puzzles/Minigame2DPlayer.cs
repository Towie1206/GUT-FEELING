using UnityEngine;

public class Minigame2DPlayer : MonoBehaviour
{
    [Header("Movement 2D")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private Transform visualModel;
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private Animator animator;

    [Header("Interaction 2D")]
    [SerializeField] private float interactRadius = 0.8f;
    [SerializeField] private LayerMask interactableLayer;

    private Rigidbody2D rb2D;
    private PlayerInput input;
    private Vector2 currentMoveInput;
    private Vector2 spawnPosition;
    private IMinigame2DInteractable currentTarget;

    public IMinigame2DInteractable CurrentTarget => currentTarget;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        rb2D.gravityScale = 0f;
        rb2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        spawnPosition = transform.position;

        input = new PlayerInput();
    }

    private void OnEnable()
    {
        input?.Enable();
    }

    private void OnDisable()
    {
        input?.Disable();
        currentMoveInput = Vector2.zero;
        rb2D.linearVelocity = Vector2.zero;
        currentTarget?.SetHighlight(false);
        currentTarget = null;
    }

    private void Update()
    {
        currentMoveInput = input.Player.Move.ReadValue<Vector2>();
        if(input.Player.Interact.WasPressedThisFrame())
            TryInteract();
        // 3. (Tùy chọn) Nếu có gắn Animator, cập nhật biến bool "IsMoving"

        bool isMoving = currentMoveInput.sqrMagnitude > 0.01f;
        
        animator.SetBool("IsMoving", isMoving);

        if(isMoving)
        {
            float targetY = Mathf.Atan2(currentMoveInput.x, currentMoveInput.y) * Mathf.Rad2Deg;
            visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, Quaternion.Euler(0f, targetY, 0f), turnSpeed * Time.deltaTime);
        }

        ScanForInteractable();
    }

    private void FixedUpdate()
    {
        rb2D.linearVelocity = currentMoveInput.normalized * moveSpeed;
    }

    // Quét vòng tròn quanh nhân vật 2D để tìm đồ vật có gắn IMinigame2DInteractable.
    private void ScanForInteractable()
    {

        Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRadius, interactableLayer);

        //out để "nhét" cái Component tìm được vào thẳng biến interactable mà khai báo ngay trong ngoặc
        //IMinigame2DInteractable interactable = hit.GetComponent<IMinigame2DInteractable>();
        if (hit != null && hit.TryGetComponent(out IMinigame2DInteractable interactable) && interactable.CanInteract)
        {
            if (interactable != currentTarget)
            {
                currentTarget?.SetHighlight(false);
                currentTarget = interactable;
                currentTarget.SetHighlight(true);
            }

        }
        else
        {
            currentTarget?.SetHighlight(false);
            currentTarget = null;
        }


    }

    // Được gọi khi người chơi bấm phím tương tác [E] trong lúc chơi Minigame 2D.
    public void TryInteract()
    {
        if (currentTarget != null && currentTarget.CanInteract)
            currentTarget.Interact2D(this);
    }

    // Đưa nhân vật 2D về vị trí xuất phát ban đầu khi Reset puzzle.
    public void ResetPlayer()
    {
        transform.position = spawnPosition;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
