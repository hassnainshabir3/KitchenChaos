using System;
using System.ComponentModel;
using UnityEngine;

public class CuttingCounterVisuals : MonoBehaviour
{
    private const string Cut = "Cut";
    [SerializeField] private CuttingCounter cuttingCounter;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        cuttingCounter.OnCut += CuttingCounter_Animation;
    }

    private void CuttingCounter_Animation(object sender, EventArgs e)
    {
        animator.SetTrigger(Cut);
    }
}
