using System;
using System.Collections;
using UnityEngine;

public enum PhoneState
{
    Dead, // chờ UI báo người chơi đã kéo dây sạc cắm vào cổng
    Charging, // đợi vài giây sạc pin rồi tự chuyển sang Lockscreen
    LockScreen, // nhập mật khẩu 6 số 101206 từ ngày sinh 10/12/2006 trên CCCD Nguyễn Công Bằng
    DraftMessage // mở khóa thành công hiện tin nhắn nháp dẫn tới tủ quần áo bí mật, bật cờ StoryFlag.PhoneUnlocked & LastTenantMessageRead, gọi CompletePuzzle()
}

public class PhoneChargingPuzzle : BasePuzzle, IInteractable
{
    public string InteractionPrompt => isOpen ? string.Empty : "[E] Check Phone";

    public event Action<PhoneState> OnStateChanged;
    public event Action<int> OnInputChanged;
    public event Action<bool> OnPanelChanged;
    public event Action<float> OnPowerChanged;
    public event Action OnWrongPassword;

    [SerializeField] private ItemSocket phoneSocket;

    [SerializeField] private string password = "101206";
    public int passwordLength => password.Length;
    private bool isOpen = false;
    private string currentInput;
    private float currentPower;
    private PhoneState currentState;
    private Player currentPlayer;
    private Collider col;

    private void Awake()
    {
        col = GetComponent<Collider>();
        col.enabled = false;
        currentInput = string.Empty;
        currentState = PhoneState.Dead;
        currentPower = 0;
    }

    private void OnEnable()
    {
        phoneSocket.OnItemPlaced += HandleOnPlace;
    }
    private void OnDisable()
    {
        phoneSocket.OnItemPlaced -= HandleOnPlace;
    }

    private void HandleOnPlace()
    {
        col.enabled = true;
    }

    public void Interact(Player player)
    {
        if (isOpen) return;

        OpenPhone();
        player.stateMachine.ChangeState(player.puzzleState);

        currentPlayer = player;
    }

    public override void EvaluatePuzzle()
    {
        if (!isOpen || IsSolved || currentState != PhoneState.LockScreen) return;

        if (currentInput != password)
        {
            OnWrongPassword?.Invoke();
            currentInput = string.Empty;
        }

        else if (currentInput == password)
        {
            CompletePuzzle();
            StoryEventBus.Instance.SetFlag(StoryFlag.LastTenantMessageRead, true);
            currentState = PhoneState.DraftMessage;
            OnStateChanged?.Invoke(currentState);
        }
    }

    public override void ResetPuzzle()
    {
        currentInput = string.Empty;
        OnInputChanged?.Invoke(currentInput.Length);
    }

    public void InputDigit(string digit)
    {
        if (IsSolved || !isOpen || currentInput.Length >= passwordLength || currentState != PhoneState.LockScreen) return;

        currentInput += digit;
        OnInputChanged?.Invoke(currentInput.Length);
    }

    private void OpenPhone()
    {
        if (isOpen) return;
        isOpen = true;
        OnStateChanged?.Invoke(currentState); // chọn đúng panel để mở 
        OnPanelChanged?.Invoke(true); // mở panel gốc ( gameobj cha )
    }

    public void ClosePhone()
    {
        if (!isOpen) return;
        isOpen = false;

        if (currentPlayer != null)
        {
            currentPlayer.stateMachine.ChangeState(currentPlayer.freeState);
            currentPlayer = null;
        }

        OnPanelChanged?.Invoke(false);
    }

    public void OnCharging()
    {
        if (currentState != PhoneState.Dead) return;
        currentState = PhoneState.Charging;

        OnStateChanged?.Invoke(currentState);

        StoryEventBus.Instance.SetFlag(StoryFlag.PhonePluggedIn, true);

        StartCoroutine(PhoneCharging());
    }

    private IEnumerator PhoneCharging()
    {
        WaitForSeconds wait = new WaitForSeconds(1f);
        while (currentPower < 100)
        {
            yield return wait;
            currentPower++;
            OnPowerChanged?.Invoke(currentPower);
            if (currentPower == 5)
            {
                currentState = PhoneState.LockScreen;
                OnStateChanged?.Invoke(PhoneState.LockScreen);
            }
        }
    }
}
