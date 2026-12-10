using System;
using UnityEngine;
using UnityEngine.Rendering;


//dùng để chuyển state và mở UI panel xem thông tin, không dùng để mở puzzle UI panel
public class UIPanelInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionPrompt;
    [SerializeField] private GameObject uiPanel;
    [SerializeField] private Volume blurVolume;

    private bool isPanelOpen = false;
    private Player currentPlayer;
    public string InteractionPrompt => isPanelOpen ? string.Empty : interactionPrompt;

    private void Awake()
    {
        uiPanel.SetActive(false);
    }

    private void Update()
    {
        if (isPanelOpen && currentPlayer != null)
        {
            if(currentPlayer.input.Player.Zoom.WasPressedThisFrame() || currentPlayer.input.Player.StandUp.WasPressedThisFrame())
            {
                ClosePanel();
            }
        }
    }

    public void Interact(Player player)
    {
        player.stateMachine.ChangeState(player.puzzleState);
        currentPlayer = player;
        isPanelOpen = true;
        uiPanel.SetActive(true);
        blurVolume.weight = 1f;
    }

    public void ClosePanel()
    {
        isPanelOpen = false;
        uiPanel.SetActive(false);
        blurVolume.weight = 0f;
        if (currentPlayer != null)
        {
            currentPlayer.stateMachine.ChangeState(currentPlayer.freeState);
            currentPlayer = null;
        }
    }
}
