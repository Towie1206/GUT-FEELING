using System;
using System.Collections;
using UnityEngine;

public class SafeKeypadPuzzle : BasePuzzle, IInteractable
{
    private bool isOpen = false;
    private string currentInput = string.Empty;
    [SerializeField] private string correctCode = "2412"; // Mã số đúng để mở két sắt
    [SerializeField] private Transform safeDoorPivot; // Bản lề cửa két sắt
    private Quaternion openRotation = Quaternion.Euler(0, -95, 0);
    public string InteractionPrompt => (isOpen || IsSolved) ? string.Empty : "[E] Open Keypad";
    private Player currentPlayer;
    private Coroutine delayCoroutine;

    public event Action<bool> OnKeypadChanged;
    public event Action<string> OnInputChanged;
    public event Action OnWrongCode;

    private Collider col;
    private void Awake()
    {
        col = GetComponent<Collider>();
    }

    public void Interact(Player player)
    {
        if (IsSolved || isOpen) return;
        OpenKeypad();
        player.stateMachine.ChangeState(player.puzzleState);
        currentPlayer = player;
    }

    public void InputDigit(string digit)
    {
        if (IsSolved || !isOpen || currentInput.Length >= 4) return;

        currentInput += digit;
        OnInputChanged?.Invoke(currentInput);
    }

    public void OpenKeypad()
    {
        if (isOpen) return;
        isOpen = true;
        OnKeypadChanged?.Invoke(true);
    }

    public void CloseKeypad()
    {
        if (!isOpen) return;

        isOpen = false;
        OnKeypadChanged?.Invoke(false);
        if (currentPlayer != null)
        {
            currentPlayer.stateMachine.ChangeState(currentPlayer.freeState);
            currentPlayer = null;
        }
    }

    override public void EvaluatePuzzle() // khi người chơi bấm nút OK, kiểm tra chuỗi nhập hiện tại với mật mã đúng
    {
        if (isOpen == false || IsSolved) return;

        if (currentInput != correctCode)
        {
            OnWrongCode?.Invoke();
            currentInput = string.Empty;
        }

        else if (currentInput == correctCode)
        {
            CompletePuzzle();
            if (delayCoroutine != null)
            {
                StopCoroutine(delayCoroutine);
            }
            delayCoroutine = StartCoroutine(DelayTillClose());
        }

    }

    override public void ResetPuzzle()
    {
        currentInput = string.Empty;
        OnInputChanged?.Invoke(currentInput);
    }

    private IEnumerator DelayTillClose()
    {
        yield return new WaitForSeconds(1.5f);
        CloseKeypad();
        float t = 0;
        Quaternion startRotation = safeDoorPivot.localRotation;
        while (t < 1f)
        {
            t += Time.deltaTime;
            safeDoorPivot.localRotation = Quaternion.Slerp(startRotation, openRotation, t);
            yield return null;
        }
        safeDoorPivot.localRotation = openRotation; // Đảm bảo cửa két sắt mở hoàn toàn
        yield return new WaitForSeconds(.5f);
        delayCoroutine = null;
        col.enabled = false; // Tắt collider để tương các đồ bên trong 
    }
}
