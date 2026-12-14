
using TMPro;
using UnityEngine;

public class ControlsHintUI : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private TMP_Text controlsHintText;

    private void OnEnable()
    {
        player.OnControlHintChanged += UpdateControlsHint;
    }

    private void OnDisable()
    {
        player.OnControlHintChanged -= UpdateControlsHint;
    }

    private void Awake()
    {
        controlsHintText.text = string.Empty;
    }

    private void UpdateControlsHint(ControlHintMode mode)
    {
        switch (mode)
        {
            case ControlHintMode.HoldingUseItem:
                controlsHintText.text = "[LMB] Use  |  [G] Drop";
                break;
            case ControlHintMode.HoldingHoldItem:
                controlsHintText.text = "[LMB] Hold to Use  |  [G] Drop";
                break;
            case ControlHintMode.Sofa:
                controlsHintText.text = "[Space] Stand up";
                break;
            case ControlHintMode.Inspect:
                controlsHintText.text = "[LMB] Rotate  |  [RMB] Put back";
                break;
            case ControlHintMode.None:
                controlsHintText.text = string.Empty;
                break;
        }
    }
}
