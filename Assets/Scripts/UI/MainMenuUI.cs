using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            // CLICKED
            Loader.LoadScene(Loader.Scene.GameScene);
        });
        quitButton.onClick.AddListener(() =>
        {
            // CLICKED
            Application.Quit();
        });

        Time.timeScale = 1f;
    }
}
