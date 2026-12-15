using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private Transform iconTemplete;

    private void Awake()
    {
        iconTemplete.gameObject.SetActive(false);
    }
    public void SetRecipeSO(RecipeSO recipeSO)
    {
        recipeNameText.text = recipeSO._recipeName;

        foreach (Transform child in iconContainer)
        {
            if (child == iconTemplete) continue;

            Destroy(child.gameObject);

        }

        foreach (KitchenObjectSO kitchenObjectSO in recipeSO._kitchenObjectSOList)
        {
            Transform iconTransform = Instantiate(iconTemplete, iconContainer);
            iconTransform.GetComponent<Image>().sprite = kitchenObjectSO._sprite;
            iconTransform.gameObject.SetActive(true);


        }





    }

}
