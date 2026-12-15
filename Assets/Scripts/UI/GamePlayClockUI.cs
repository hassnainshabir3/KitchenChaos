using UnityEngine;
using UnityEngine.UI;

public class GamePlayClockUI : MonoBehaviour
{


    [SerializeField] private Image timerImage;

    private void Awake()
    {
        timerImage.fillAmount = 0;
    }
    private void Update()
    {
        timerImage.fillAmount = KitchenGameManager.Instance.GetGamePlayingTimerNormalized();
    }



}
