using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class Minigame2DTodoUI : MonoBehaviour
{
    [SerializeField] private GameObject minigameHUDRoot;
    [SerializeField] private TextMeshProUGUI todoListText;
    [SerializeField] private RoomEscapeMinigame minigame;

    // Tái sử dụng 1 StringBuilder để tránh sinh rác GC mỗi lần refresh
    private readonly StringBuilder sb = new StringBuilder(128);

    private void OnEnable()
    {
        minigame.OnStateChanged += HandleStateChanged;
        minigame.OnTasksUpdated += RefreshTodoList2D;
    }

    private void OnDisable()
    {
        minigame.OnStateChanged -= HandleStateChanged;
        minigame.OnTasksUpdated -= RefreshTodoList2D;
    }

    private void Awake()
    {
        minigameHUDRoot.SetActive(false);
    }

    private void HandleStateChanged(PCState state)
    {
        minigameHUDRoot.SetActive(state == PCState.Playing2D);
    }


    public void RefreshTodoList2D(IReadOnlyList<Minigame2DTaskItem> routineTasks, Minigame2DTaskItem finalTask)
    {
        sb.Clear();

        // Duyệt qua routineTasks, dùng sb.AppendLine(...) để ghi từng dòng (đã xong thì bọc <s>...</s>, chưa xong thì để [ ])
        // Nếu finalMirrorTask đã mở khóa (IsUnlocked) thì sb.AppendLine thêm dòng nhiệm vụ gương cuối cùng.

        foreach (var task in routineTasks)
        {
            if (task.IsCompleted)
                sb.AppendLine("<s> [x] " + task.TaskDescription + " </s>");
            else
                sb.AppendLine("[ ] " + task.TaskDescription);
        }

        if (finalTask.IsUnlocked)
            sb.AppendLine("[ ] " + finalTask.TaskDescription);

        // Bước 3: Gán kết quả lên UI
        todoListText.text = sb.ToString();
    }
}
