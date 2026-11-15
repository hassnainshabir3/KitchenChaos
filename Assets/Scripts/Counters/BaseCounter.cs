using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenObjectParent
{

    [SerializeField] private Transform counterTopPoint;



    private KitchenObject kitchenObject;

    public virtual void GetInteract(Player player)
    {
        Debug.LogError("BaseCounter.GetInteract();");
    }
    public virtual void GetInteractAlternate(Player player)
    {
        // Debug.LogError("BaseCounter.GetInteractAlternate();");
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }
    public void ClearKitchenObject() // first clear the preivious counter 
    {
        kitchenObject = null;
    }
    public void SetKitchenObject(KitchenObject kitchenObject) // then set new counter
    {
        this.kitchenObject = kitchenObject;
    }
    public KitchenObject GetKitchenObject()
    {
        return kitchenObject;
    }

    public bool HasKitchenObject()
    {
        return kitchenObject != null;
    }
}
