using System;
using UnityEngine;
using UnityEngine.Rendering;

public class BookInteract : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionPrompt;
    [SerializeField] private Volume blurVolume;

    private Player currentPlayer;
    private bool isBookOpen = false;

    public event Action<bool> OnInteract;
    public string InteractionPrompt => isBookOpen ? string.Empty : interactionPrompt;

    private void Update()
    {
        if(currentPlayer != null && isBookOpen)
        {
            if (currentPlayer.input.Player.Zoom.WasPressedThisFrame() || currentPlayer.input.Player.StandUp.WasPressedThisFrame())
            {
                CloseBook();
            }
        }
    }
    public void Interact(Player player)
    {
        if (isBookOpen) return;
        currentPlayer = player;
        player.stateMachine.ChangeState(currentPlayer.puzzleState);
        OnInteract?.Invoke(true);
        isBookOpen = true;
        blurVolume.weight = 1f;
    }

    public void CloseBook()
    {
        if (currentPlayer != null)
        {
            currentPlayer.stateMachine.ChangeState(currentPlayer.freeState);
            currentPlayer = null;
        }

        OnInteract?.Invoke(false);
        isBookOpen = false;
        blurVolume.weight = 0f;
    }
}
