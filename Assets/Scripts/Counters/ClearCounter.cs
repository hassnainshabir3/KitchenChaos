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

            }
            else
            {
                //player has nothing carrying
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }
}
