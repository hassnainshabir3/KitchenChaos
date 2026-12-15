using System;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.TextCore;
using UnityPipeline.System.Reflection.Metadata;

public class Player : MonoBehaviour, IKitchenObjectParent
{


    public static Player Instance { get; private set; }


    public event EventHandler OnPickSomething;
    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSelectedCounterChanged;
    public class OnSelectedCounterChangedEventArgs
    {
        public BaseCounter selectedCounter;
    }



    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private GameInputs gameInputs;
    [SerializeField] private LayerMask counterLayerMask;
    [SerializeField] private Transform KitchenObjectHoldPoint;





    private bool isWalking;
    private Vector3 lastInteraction;
    private BaseCounter selectedCounter;
    private KitchenObject kitchenObject;




    private void Awake()
    {
        if (Instance != null) { Debug.LogError("There is more than one Player Instances"); }

        else { Instance = this; }


    }

    private void Start()
    {
        gameInputs.OnInteractAction += GameInputs_Interaction;
        gameInputs.OnInteractAlternateAction += GameInputs_AlternateInteraction;
    }

    private void GameInputs_AlternateInteraction(object sender, EventArgs e)
    {

        if (!KitchenGameManager.Instance.IsGamePlayingState()) return;

        if (selectedCounter != null)
        {
            selectedCounter.GetInteractAlternate(this);
        }
    }

    private void GameInputs_Interaction(object sender, EventArgs e)
    {
        if (!KitchenGameManager.Instance.IsGamePlayingState()) return;


        if (selectedCounter != null)
        {
            selectedCounter.GetInteract(this);
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleInsteraction();
    }

    private void HandleInsteraction()
    {
        // it simply handle the interaction between objects 
        Vector2 inputVector = gameInputs.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);

        // keep the data of last movement
        if (moveDir != Vector3.zero)
        {
            lastInteraction = moveDir;
        }

        // take the collision data and interaction logic
        float interactionDistance = 2f;
        if (Physics.Raycast(transform.position, lastInteraction, out RaycastHit raycastHit, interactionDistance, counterLayerMask))
        {
            if (raycastHit.transform.TryGetComponent(out BaseCounter baseCounter))
            {
                //has clear counter refrence
                if (baseCounter != selectedCounter)
                {
                    SetSelectedCounter(baseCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }

    private void HandleMovement()
    {
        // GetInnput and tranfered into V-3
        Vector2 inputVector = gameInputs.GetMovementVectorNormalized();

        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);


        //collision detection
        float moveDistance = moveSpeed * Time.deltaTime;
        float playerRadius = .7f;
        float playerHieght = 2f;
        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHieght, playerRadius, moveDir, moveDistance);


        //player movement logic 
        if (!canMove)
        {
            // canmove towards 

            // move in X-Direction
            Vector3 moveDirX = new Vector3(moveDir.x, 0, 0).normalized;
            canMove = (moveDirX.x < -0.5 || moveDirX.x < +0.5) && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHieght, playerRadius, moveDirX, moveDistance);
            if (canMove)
            {
                // assign the X value
                //can move only in X Direction 

                moveDir = moveDirX;
            }
            else
            {
                // if not X direction then move in Z Direction 

                // Atttempt Z-Direction
                Vector3 moveDirZ = new Vector3(0, 0, moveDir.z).normalized;
                canMove = (moveDirX.z < -0.5 || moveDirX.z < +0.5) && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHieght, playerRadius, moveDirZ, moveDistance);
                if (canMove)
                {
                    // assign the Z value
                    // Can move only in Z Direction

                    moveDir = moveDirZ;
                }
                else
                {
                    // cannot move in any direction
                }
            }
        }

        //move in any direction if canMove - true
        if (canMove)
        {
            transform.position += moveDir * moveDistance;
        }

        // for animation 
        isWalking = moveDir != Vector3.zero;


        // player rotation
        float rotateSpeed = 20f;
        if (moveDir != Vector3.zero)
            transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotateSpeed);
    }
    private void SetSelectedCounter(BaseCounter selectedCounter)
    {
        this.selectedCounter = selectedCounter;
        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArgs
        {
            selectedCounter = selectedCounter
        });
    }


    public bool GetIsWalking()
    {
        //return true if is walking  
        return isWalking;
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return KitchenObjectHoldPoint;
    }
    public void ClearKitchenObject() // first clear the preivious counter 
    {
        kitchenObject = null;
    }
    public void SetKitchenObject(KitchenObject kitchenObject) // then set new counter
    {
        this.kitchenObject = kitchenObject;
        if (kitchenObject != null)
            OnPickSomething?.Invoke(this, EventArgs.Empty);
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
