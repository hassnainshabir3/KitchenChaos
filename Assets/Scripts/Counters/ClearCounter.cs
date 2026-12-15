using System.Xml;
using UnityEngine;

public class ClearCounter : BaseCounter
{


    public override void GetInteract(Player player)
    {
        if (!HasKitchenObject())
        {
            // there is no kitchen object

            if (player.HasKitchenObject())
            {
                // then shift the kitchen object to clear counter and send also parent this clear counter to parent 
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else
            {
                // player has nothing carrying 

            }

        }
        else
        {
            // has kitchen object
            if (player.HasKitchenObject())
            {
                //player carrying somthing
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    //player is holding a plate 
                    if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetkitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();
                    }

                }
                else
                {
                    // Player is not carrying a plate
                    if (this.GetKitchenObject().TryGetPlate(out plateKitchenObject))
                    {
                        // This counter holding a plate 
                        if (plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetkitchenObjectSO()))
                        {
                            player.GetKitchenObject().DestroySelf();

                        }
                    }
                }

            }
            else
            {
                //player has nothing carrying
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }
}
