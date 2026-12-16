using UnityEngine;

public class DeadPhoneItem : HoldableItemBase
{
    [SerializeField] private DialogueData deadDialogue;

    public override void Interact(Player player)
    {
        if (!StoryEventBus.Instance.HasFlag(StoryFlag.ChargerFound))
        {
            StoryEventBus.Instance.RequestDialogue(deadDialogue);
            return;
        }
        base.Interact(player);
    }


    public override void OnPlace(Transform socketPoint)
    {
        base.OnPlace(socketPoint);
        col.enabled = false;
    }
}
