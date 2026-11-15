using System;
using System.ComponentModel;
using UnityEngine;

public class ContainerCounterVisuals : MonoBehaviour
{
    private const string OPEN_CLOSE = "OpenClose";
    [SerializeField] private ContainerCounter containerCounter;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        containerCounter.OnPlayerGrabbedObject += ContianerCounter_Animation;
    }

    private void ContianerCounter_Animation(object sender, EventArgs e)
    {
        animator.SetTrigger(OPEN_CLOSE);
    }
}
