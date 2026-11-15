using UnityEngine;

public class LookAtCamra : MonoBehaviour
{
    public enum Mode
    {
        LookAt,
        LookAtInverted,
        CameraForward,
        CameraForwardInverted,

    }
    [SerializeField]
    private Mode mode
    ;
    private void LateUpdate()
    {
        switch (mode)
        {
            case Mode.LookAt:
                transform.LookAt(Camera.main.transform);

                break;
            case Mode.LookAtInverted:
                Vector3 lookAtDirection = transform.position - Camera.main.transform.position;
                transform.LookAt(lookAtDirection);

                break;
            case Mode.CameraForward:
                transform.forward = Camera.main.transform.position;

                break;
            case Mode.CameraForwardInverted:
                transform.forward = Camera.main.transform.position;
                
                break;

        }
    }
}
