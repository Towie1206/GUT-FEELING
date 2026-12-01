using UnityEngine;
using UnityEngine.Rendering;

public class PCMonitorEffects : MonoBehaviour
{
    [SerializeField] private RoomEscapeMinigame minigame;
    [SerializeField] private Volume pcMinigameVolume;
    [SerializeField] private AudioSource pcAudioSource;

    private void Awake()
    {
        if (pcMinigameVolume != null) pcMinigameVolume.weight = 0f;
    }

    private void OnEnable()
    {
        if (minigame != null)
            minigame.OnStateChanged += HandleAppRunningChanged;
    }

    private void OnDisable()
    {
        if (minigame != null)
            minigame.OnStateChanged -= HandleAppRunningChanged;
    }

    private void HandleAppRunningChanged(PCState state)
    {
        bool isRunning = (state == PCState.Playing2D);
        if (pcMinigameVolume != null) pcMinigameVolume.weight = isRunning ? 1f : 0f;
        if (pcAudioSource != null)
        {
            if (isRunning == true)
                pcAudioSource.Play();
            else
                pcAudioSource.Stop();
        }
    }
}
