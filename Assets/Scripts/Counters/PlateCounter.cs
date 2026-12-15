using System;
using System.ComponentModel;
using UnityEngine;

public class PlateCounter : BaseCounter
{

    public event EventHandler OnPlateSpawned;
    public event EventHandler OnPlateRemoved;

    [SerializeField] private KitchenObjectSO plateKitchenObjectSO;


    private float spawnPlateTimer;
    private float spawnPlateTimerMax = 4f;
    private int plateSpawnedAmount;
    private int playerSpawnedAmountMax = 4;



    private void Update()
    {
        spawnPlateTimer += Time.deltaTime;
        if (KitchenGameManager.Instance.IsGamePlayingState() && spawnPlateTimer > spawnPlateTimerMax)
        {
            spawnPlateTimer = 0f;
            if (plateSpawnedAmount < playerSpawnedAmountMax)
            {
                plateSpawnedAmount++;
                OnPlateSpawned?.Invoke(this, EventArgs.Empty);

            }
        }
    }

    public override void GetInteract(Player player)
    {
        if (!player.HasKitchenObject())
        {
            // Player Has nothing
            if (plateSpawnedAmount > 0)
            {
                // plateCounter has atleat one plate
                plateSpawnedAmount--;
                KitchenObject.GetSpawnedKitchenObject(plateKitchenObjectSO, player);
                OnPlateRemoved?.Invoke(this, EventArgs.Empty);

            }
        }
    }
}
