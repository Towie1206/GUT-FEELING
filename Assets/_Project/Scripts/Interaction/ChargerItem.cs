using UnityEngine;

public class ChargerItem : HoldableItemBase
{

    public override void OnPlace(Transform socketPoint)
    {
        base.OnPlace(socketPoint);
        col.enabled = false;
        StoryEventBus.Instance.SetFlag(StoryFlag.ChargerFound, true);
    }
}
