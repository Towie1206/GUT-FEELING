using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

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

    [Header("3. 2D To-Do List UI & Audio")]
    [SerializeField] private GameObject minigameHUDRoot;
    [SerializeField] private TextMeshProUGUI todoListText;
    [SerializeField] private AudioSource pcAudioSource;
    [SerializeField] private float exitDelayOnComplete = 1.5f;

    [SerializeField] private DialogueData doneMinigame;

    private const int ActiveCamPriority = 20;
    private const int InactiveCamPriority = 0;

    private Player currentPlayer;
    private bool isUsingPC;

    public bool IsUsingPC => isUsingPC;

    public string InteractionPrompt => (isUsingPC || IsSolved) ? string.Empty : "[E] Use Computer";

    private void Start()
    {
        minigame2DCamera.enabled = false;
        minigame2DWorldRoot.SetActive(false);
        minigameHUDRoot.SetActive(false);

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

        if (isUsingPC && currentPlayer.input.Player.Zoom.WasPressedThisFrame() || isUsingPC && currentPlayer.input.Player.StandUp.WasPressedThisFrame())
            ExitPC();
    }

    public void Interact(Player player)
    {

        if (IsSolved)
        {
            StoryEventBus.Instance.RequestDialogue(doneMinigame);
            return;
        }
        else if (isUsingPC) return;

        currentPlayer = player;
        OpenPCDesktop();
    }

    // Bước 1: Ngồi vào bàn máy tính -> Zoom camera vào màn hình Windows Desktop và mở khóa chuột để người chơi click icon.
    public void OpenPCDesktop()
    {
        isUsingPC = true;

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
        windowsDesktopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        minigame2DCamera.enabled = true;
        minigame2DWorldRoot.SetActive(true);
        minigameHUDRoot.SetActive(true);
        RefreshTodoList2D();

        if (pcAudioSource != null)
            pcAudioSource.Play();
    }

    // Rời khỏi máy tính PC, trả góc nhìn về 3D FPS.
    public void ExitPC()
    {
        isUsingPC = false;
        minigame2DCamera.enabled = false;
        minigame2DWorldRoot.SetActive(false);
        minigameHUDRoot.SetActive(false);
        pcMonitorVCam.Priority = InactiveCamPriority;
        currentPlayer.stateMachine.ChangeState(currentPlayer.freeState);
    }

    private void HandleRoutineTaskCompleted(Minigame2DTaskItem completedTask)
    {

        if (AreAllRoutineTasksCompleted() == true)
            finalMirrorTask.SetUnlocked(true);

        RefreshTodoList2D();

    }

    private void HandleFinalMirrorTaskCompleted(Minigame2DTaskItem mirrorTask)
    {
        RefreshTodoList2D();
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

    public void RefreshTodoList2D()
    {
        // Bước 1: Mở sổ nháp
        StringBuilder sb = new StringBuilder();

        // Bước 2: Duyệt qua routineTasks, dùng sb.AppendLine(...) để ghi từng dòng (đã xong thì bọc <s>...</s>, chưa xong thì để [ ])
        // Nếu finalMirrorTask đã mở khóa (IsUnlocked) thì sb.AppendLine thêm dòng nhiệm vụ gương cuối cùng.

        foreach (var task in routineTasks)
        {
            if (task.IsCompleted)
                sb.AppendLine("<s> [x] " + task.TaskDescription + " </s>");
            else
                sb.AppendLine("[ ] " + task.TaskDescription);
        }

        if (finalMirrorTask.IsUnlocked)
            sb.AppendLine("[ ] " + finalMirrorTask.TaskDescription);

        // Bước 3: Gán kết quả lên UI
        todoListText.text = sb.ToString();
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
        RefreshTodoList2D();
    }

    private IEnumerator ExitPCAfterCompleted()
    {
        yield return new WaitForSeconds(exitDelayOnComplete);
        ExitPC();
    }
}
