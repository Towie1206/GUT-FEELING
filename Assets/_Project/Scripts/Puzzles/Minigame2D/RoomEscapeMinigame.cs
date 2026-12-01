using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public enum PCState
{
    Off,
    Desktop,
    Playing2D
}

public class RoomEscapeMinigame : BasePuzzle, IInteractable
{
    [Header("1. Cinemachine & 2D World Roots")]
    [SerializeField] private CinemachineCamera pcMonitorVCam;
    [SerializeField] private Camera minigame2DCamera;
    [SerializeField] private GameObject windowsDesktopPanel;
    [SerializeField] private GameObject minigame2DWorldRoot;

    [Header("2. 2D Tasks Progression")]
    [Tooltip("Các việc vặt / nhặt hint ban đầu trong căn hộ 2D trước khi dẫn tới chiếc gương.")]
    [SerializeField] private List<Minigame2DTaskItem> routineTasks = new List<Minigame2DTaskItem>();
    [Tooltip("Nhiệm vụ chốt hạ: Kiểm tra chiếc gương nhà vệ sinh 2D để lộ két sắt.")]
    [SerializeField] private Minigame2DTaskItem finalMirrorTask;

    [SerializeField] private DialogueData doneMinigame;

    [SerializeField] private float exitDelayOnComplete = 1.5f;

    public PCState CurrentState { get; private set; }
    public event Action<IReadOnlyList<Minigame2DTaskItem>, Minigame2DTaskItem> OnTasksUpdated;

    public event Action<PCState> OnStateChanged;

    private const int ActiveCamPriority = 20;
    private const int InactiveCamPriority = 0;

    private Player currentPlayer;
    public bool IsUsingPC => CurrentState != PCState.Off;

    public string InteractionPrompt => (IsUsingPC || IsSolved) ? string.Empty : "[E] Use Computer";

    private void Start()
    {
        minigame2DCamera.enabled = false;
        minigame2DWorldRoot.SetActive(false);

        foreach (var task in routineTasks)
        {
            task.OnTaskCompleted += HandleRoutineTaskCompleted;
        }

        finalMirrorTask.OnTaskCompleted += HandleFinalMirrorTaskCompleted;

        finalMirrorTask.SetUnlocked(routineTasks.Count == 0);

    }

    private void OnDestroy()
    {
        foreach (var task in routineTasks)
        {
            task.OnTaskCompleted -= HandleRoutineTaskCompleted;
        }

        finalMirrorTask.OnTaskCompleted -= HandleFinalMirrorTaskCompleted;
    }

    private void Update()
    {

        if (IsUsingPC && currentPlayer.input.Player.Zoom.WasPressedThisFrame() || IsUsingPC && currentPlayer.input.Player.StandUp.WasPressedThisFrame())
            ExitPC();
    }

    private void SetState(PCState newState)
    {
        if (CurrentState == newState) return;
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }

    public void Interact(Player player)
    {

        if (IsSolved)
        {
            StoryEventBus.Instance.RequestDialogue(doneMinigame);
            return;
        }
        else if (IsUsingPC) return;

        currentPlayer = player;
        OpenPCDesktop();
    }

    // Bước 1: Ngồi vào bàn máy tính -> Zoom camera vào màn hình Windows Desktop và mở khóa chuột để người chơi click icon.
    public void OpenPCDesktop()
    {
        SetState(PCState.Desktop);

        currentPlayer.stateMachine.ChangeState(currentPlayer.cutsceneState);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        pcMonitorVCam.Priority = ActiveCamPriority;
        windowsDesktopPanel.SetActive(true);
    }

    // Bước 2: Gắn hàm này vào sự kiện OnClick() của nút Icon "RoomEscape.exe" trên màn hình Windows Desktop!
    // Khi người chơi click đúp/click vào icon game -> Ẩn màn hình Desktop và mở bung cửa sổ thế giới 2D.
    public void LaunchRoomEscapeApp()
    {
        SetState(PCState.Playing2D);
        windowsDesktopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        minigame2DCamera.enabled = true;
        minigame2DWorldRoot.SetActive(true);
        NotifyTasksUpdated();
    }

    // Rời khỏi máy tính PC, trả góc nhìn về 3D FPS.
    public void ExitPC()
    {
        if (CurrentState == PCState.Off) return;

        SetState(PCState.Off);
        minigame2DCamera.enabled = false;
        minigame2DWorldRoot.SetActive(false);
        windowsDesktopPanel.SetActive(false);
        pcMonitorVCam.Priority = InactiveCamPriority;
        currentPlayer.stateMachine.ChangeState(currentPlayer.freeState);
    }

    private void HandleRoutineTaskCompleted(Minigame2DTaskItem completedTask)
    {
        if (AreAllRoutineTasksCompleted() == true)
            finalMirrorTask.SetUnlocked(true);

        NotifyTasksUpdated();
    }

    private void HandleFinalMirrorTaskCompleted(Minigame2DTaskItem mirrorTask)
    {
        NotifyTasksUpdated();
        EvaluatePuzzle();
    }

    private bool AreAllRoutineTasksCompleted()
    {
        foreach (var task in routineTasks)
        {
            if (!task.IsCompleted)
                return false;
        }
        return true;
    }

    public override void EvaluatePuzzle()
    {

        if (finalMirrorTask != null && finalMirrorTask.IsCompleted)
        {
            StoryEventBus.Instance.SetFlag(StoryFlag.BathroomSafeRevealed, true);
            CompletePuzzle();
            StartCoroutine(ExitPCAfterCompleted());
        }

    }

    public override void ResetPuzzle()
    {
        foreach (var task in routineTasks)
        {
            task.ResetTask();
        }
        finalMirrorTask.ResetTask();
        NotifyTasksUpdated();
    }

    private IEnumerator ExitPCAfterCompleted()
    {
        yield return new WaitForSeconds(exitDelayOnComplete);
        ExitPC();
    }

    private void NotifyTasksUpdated()
    {
        OnTasksUpdated?.Invoke(routineTasks, finalMirrorTask);
    }
}
