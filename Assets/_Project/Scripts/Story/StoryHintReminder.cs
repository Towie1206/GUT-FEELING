using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryHintReminder : MonoBehaviour
{
    [Serializable]
    public class Hint
    {
        public StoryFlag triggerFlag;         // Cờ bắt đầu đếm ngược 60s
        public StoryFlag completeFlag;        // Cờ báo hiệu đã làm xong việc này
        public float remindDelay = 60f;       // Số giây chờ trước khi nhắc
        public DialogueData hintDialogue;     // Câu suy nghĩ hiện lên dưới đáy màn hình
        public int maxRemindCount = 1;                 // Số lần tự nhắc

    }
    [SerializeField] private List<Hint> hints = new List<Hint>();

    private Coroutine activeReminderCoroutine;
    private int currentCount = 0;

    private void Start()
    {
        StoryEventBus.Instance.OnStoryFlagChanged += HandleStoryFlagChanged;
    }

    private void OnDestroy()
    {
        if (StoryEventBus.Instance != null)
            StoryEventBus.Instance.OnStoryFlagChanged -= HandleStoryFlagChanged;
    }

    private void HandleStoryFlagChanged(StoryFlag changedFlag)
    {
        //rule.triggerFlag == changedFlag
        //VÀ việc đó CHƯA hoàn thành (!StoryEventBus.Instance.HasFlag(rule.completeFlag)) thì sẽ chạy hint
        foreach (var hint in hints)
        {
            if (hint.triggerFlag == changedFlag)
            {
                if (!StoryEventBus.Instance.HasFlag(hint.completeFlag) && currentCount == 0)
                {
                    if (activeReminderCoroutine != null)
                        StopCoroutine(activeReminderCoroutine);
                    activeReminderCoroutine = StartCoroutine(ReminderTimerRoutine(hint));
                    break;
                }
            }
        }
    }

    private IEnumerator ReminderTimerRoutine(Hint hint)
    {
        while (!StoryEventBus.Instance.HasFlag(hint.completeFlag) && currentCount == 0)
        {
            yield return new WaitForSeconds(hint.remindDelay);

            if (StoryEventBus.Instance.HasFlag(hint.completeFlag))
                yield break;

            StoryEventBus.Instance.RequestDialogue(hint.hintDialogue);
            currentCount++;
        }
    }
}
