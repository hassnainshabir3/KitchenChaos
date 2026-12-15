using UnityEngine;

public class DeliveryCounter : BaseCounter
{
public static DeliveryCounter Instance {get; private set;}
    private void Awake()
    {
        Instance = this;
    }

    public override void GetInteract(Player player)
    {
        if (player.HasKitchenObject())
        {
            if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
            {
                // player hold plate as kitchen object
                //only accept plate;
                DeliveryManager.Instance.DeliveryRecipe(plateKitchenObject);
                player.GetKitchenObject().DestroySelf();
            }
        }
    }




}
