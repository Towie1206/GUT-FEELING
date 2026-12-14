using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerInput input { get; private set; }
    public StateMachine stateMachine { get; private set; }
    public PlayerFreeState freeState { get; private set; }
    public PlayerInspectState inspectState { get; private set; }
    public PlayerPhoneState phoneState { get; private set; }
    public PlayerCutsceneState cutsceneState { get; private set; }
    public PlayerSofaState sofaState { get; private set; }
    public PlayerPuzzleState puzzleState { get; private set; }

    public PlayerMovement movement { get; private set; }
    public PlayerLook look { get; private set; }
    public PlayerInspect inspect { get; private set; }

    public Vector2 moveInput { get; private set; }
    public Vector2 mousePosition { get; private set; }

    public PlayerInteraction interaction { get; private set; }
    public PlayerHand hand { get; private set; }


    public event Action<bool> OnPhoneToggled;
    public event Action<ControlHintMode> OnControlHintChanged;

    public void SetPhoneActive(bool isOpen) => OnPhoneToggled?.Invoke(isOpen);
    public void ClosePhone()
    {
        if (movement.IsSitting)
            stateMachine.ChangeState(sofaState);
        else
            stateMachine.ChangeState(freeState);
    }

    private void Start()
    {
        CutsceneController.Instance.OnCutsceneStarted += HandleCutsceneStarted;
        CutsceneController.Instance.OnCutsceneEnded += HandleCutsceneEnded;
    }

    private void Awake()
    {
        input = new PlayerInput();
        stateMachine = new StateMachine();
        freeState = new PlayerFreeState(this, stateMachine);
        inspectState = new PlayerInspectState(this, stateMachine);
        phoneState = new PlayerPhoneState(this, stateMachine);
        sofaState = new PlayerSofaState(this, stateMachine);
        cutsceneState = new PlayerCutsceneState(this, stateMachine);
        puzzleState = new PlayerPuzzleState(this, stateMachine);

        movement = GetComponent<PlayerMovement>();
        look = GetComponent<PlayerLook>();
        interaction = GetComponent<PlayerInteraction>();
        hand = GetComponent<PlayerHand>();
        inspect = GetComponent<PlayerInspect>();
        stateMachine.Initialize(freeState);
    }
    private void OnEnable()
    {
        input.Enable();

        input.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        input.Player.Look.performed += ctx => mousePosition = ctx.ReadValue<Vector2>();
        input.Player.Look.canceled += ctx => mousePosition = Vector2.zero;

        hand.OnItemChanged += RefreshHandHint;
    }
    private void OnDisable()
    {
        input.Disable();
        if (CutsceneController.Instance != null)
        {
            CutsceneController.Instance.OnCutsceneStarted -= HandleCutsceneStarted;
            CutsceneController.Instance.OnCutsceneEnded -= HandleCutsceneEnded;
        }

        hand.OnItemChanged -= RefreshHandHint;
    }

    private void Update()
    {
        stateMachine.currentState.Update();
    }

    private void HandleCutsceneStarted()
    {
        stateMachine.ChangeState(cutsceneState);
    }
    private void HandleCutsceneEnded()
    {
        stateMachine.ChangeState(freeState);
    }

    public void SetControlHint(ControlHintMode mode)
    {
        OnControlHintChanged?.Invoke(mode);
    }

    public void RefreshHandHint()
    {
        if (stateMachine.currentState != freeState) return;
        if(hand.CurrentItemHold == null)
        {
            SetControlHint(ControlHintMode.None);
            return;
        }
        if (hand.CurrentItemHold is IHoldInteractable h && h.CanHold)
        {
            SetControlHint(ControlHintMode.HoldingHoldItem);
        }
        else
        {
            SetControlHint(ControlHintMode.HoldingUseItem);
        }
    }    
}
