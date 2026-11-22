using System;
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
        public int index = 1;                     // Số lần tự nhắc
    
    }
    [SerializeField] private List<Hint> hintRules = new List<Hint>();


}
