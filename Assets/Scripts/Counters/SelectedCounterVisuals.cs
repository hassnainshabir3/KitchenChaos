using UnityEngine;

public class SelectedCounterVisuals : MonoBehaviour
{

    [SerializeField] private BaseCounter baseCounter;
    [SerializeField] private GameObject[] visualsGameobjectArray;



    private void Start()
    {
        Player.Instance.OnSelectedCounterChanged += Player_OnSelectedCounterChanged;
    }

    private void Player_OnSelectedCounterChanged(object sender, Player.OnSelectedCounterChangedEventArgs e)
    {
        if (e.selectedCounter == baseCounter)
        {
            Show();
        }
        else
        {
            Hide();
        }

    }
    private void Hide()
    {
        foreach (GameObject visualsGameObject in visualsGameobjectArray)
        {
            visualsGameObject.SetActive(false);

        }

    }
    private void Show()
    {

        foreach (GameObject visualsGameObject in visualsGameobjectArray)
        {
            visualsGameObject.SetActive(true);
        }
    }
}
