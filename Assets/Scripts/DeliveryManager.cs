using System.Collections.Generic;
using UnityEngine;
using System;

public class DeliveryManager : MonoBehaviour
{

    public static DeliveryManager Instance { get; private set; }


    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;


    [SerializeField] private RecipeListSO recipeListSO;


    private List<RecipeSO> waitingRecipeSOList;

    private float spawnRecipeTimer;
    private float spawnRecipeTimerMAx = 4f;
    private int waitingRecipeMax = 4;
    private int successfulRecipeAmount;


    private void Awake()
    {
        Instance = this;



        waitingRecipeSOList = new List<RecipeSO>();
    }

    private void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;

        if (spawnRecipeTimer <= 0)
        {
            spawnRecipeTimer = spawnRecipeTimerMAx;
            if (KitchenGameManager.Instance.IsGamePlayingState() && waitingRecipeSOList.Count < waitingRecipeMax)
            {
                if (recipeListSO._recipeSOList.Count == 0) { return; }
                RecipeSO waitingRecipeSO = recipeListSO._recipeSOList[UnityEngine.Random.Range(0, recipeListSO._recipeSOList.Count)];
                waitingRecipeSOList.Add(waitingRecipeSO);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);

            }
        }
    }
    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject)
    {
        for (int i = 0; i < waitingRecipeSOList.Count; i++)
        {
            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];

            if (waitingRecipeSO._kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
            {

                bool plateContentsMatchesRecipe = true;
                List<KitchenObjectSO> plateIngredients = new List<KitchenObjectSO>(plateKitchenObject.GetKitchenObjectSOList());
                // has the same number of ingredient
                foreach (KitchenObjectSO recipeKitchenObject in waitingRecipeSO._kitchenObjectSOList)
                {
                    // cyclying through all ingredient in the Recipe

                    bool ingredientFound = false;
                    foreach (KitchenObjectSO PlateKitchenObject in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        // cyclying through all ingredient in the Plate
                        if (PlateKitchenObject == recipeKitchenObject)
                        {
                            // Ingredient Matches!
                            ingredientFound = true;
                            break;

                        }

                    }
                    if (!ingredientFound)
                    {
                        // This Recipe Ingredient was not found on this Plate
                        plateContentsMatchesRecipe = false;
                        break;

                    }
                }
                // This Recipe Ingredient found on this Plate 
                if (plateContentsMatchesRecipe)
                {
                    // Player delivered the correct recipe
                    successfulRecipeAmount++;
                    waitingRecipeSOList.RemoveAt(i);

                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
        }
        Debug.Log("PLayer has not deliver the correct recipe");
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);

    }

    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        return waitingRecipeSOList;
    }
    public int GetSuccessfulRecipeAmount()
    {
        return successfulRecipeAmount;
    }
}
