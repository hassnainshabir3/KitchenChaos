using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ContainerCounter : BaseCounter
{


    public event EventHandler OnPlayerGrabbedObject;



    [SerializeField] private KitchenObjectSO kitchenObjectSO;




    public override void GetInteract(Player player)
    {
        if (!HasKitchenObject() && !player.HasKitchenObject())
        {
            // player has not carryig nothing
            KitchenObject.GetSpawnedKitchenObject(kitchenObjectSO, player);
            OnPlayerGrabbedObject?.Invoke(this, EventArgs.Empty);
        }
    }

}
