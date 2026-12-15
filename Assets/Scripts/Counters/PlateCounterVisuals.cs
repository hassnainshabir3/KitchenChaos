using System;
using System.Collections.Generic;
using UnityEngine;

public class PlateCounterVisuals : MonoBehaviour
{

    [SerializeField] private PlateCounter plateCounter;
    [SerializeField] private Transform counterTopPoint;
    [SerializeField] private Transform plateVisualsPrefab;

    private List<GameObject> plateVisualsGameObjectList;

    private void Awake()
    {
        plateVisualsGameObjectList = new List<GameObject>();
    }
    private void Start()
    {
        plateCounter.OnPlateSpawned += plateCounter_OnPlateSpawned;
        plateCounter.OnPlateRemoved += plateCounter_OnPlateRemoved;
    }

    private void plateCounter_OnPlateRemoved(object sender, EventArgs e)
    {
        GameObject plateGamebject  = plateVisualsGameObjectList[plateVisualsGameObjectList.Count - 1];
        plateVisualsGameObjectList.Remove(plateGamebject);
        Destroy(plateGamebject);
    }

    private void plateCounter_OnPlateSpawned(object sender, EventArgs e)
    {
        Transform plateVisualTransform = Instantiate(plateVisualsPrefab, counterTopPoint);

        float plateOffsetsY = .1f;
        plateVisualTransform.localPosition = new Vector3(0, plateOffsetsY * plateVisualsGameObjectList.Count, 0);
        plateVisualsGameObjectList.Add(plateVisualTransform.gameObject);
    }
}
