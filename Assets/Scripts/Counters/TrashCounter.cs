using UnityEngine;

public class TrashCounter : BaseCounter
{
    public override void GetInteract(Player player)
    {
        if (player.HasKitchenObject())
        {
            player.GetKitchenObject().DestroySelf();
        }
    }
}
