
// using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
// using UnityEngine.InputSystem.iOS;
using UnityEngine.UI;

public class PlateIconeSingleUI : MonoBehaviour
{
    [SerializeField] private Image image;
    public void SetKitchenObjectSO(KitchenObjectSO kitchenObjectSO)
    {
        image.sprite = kitchenObjectSO._sprite;


    }

}