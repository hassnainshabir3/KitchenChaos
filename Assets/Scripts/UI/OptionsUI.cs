using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{

    public static OptionsUI Instance { get; private set; }



    [SerializeField] private Button soundEffectButton;
    [SerializeField] private TextMeshProUGUI soundEffectText;
    [SerializeField] private Button musicButton;
    [SerializeField] private TextMeshProUGUI musicText;
    [SerializeField] private Button backButton;

    // key rebinding buttons
    [SerializeField] private Button moveUpButton;
    [SerializeField] private Button moveDownButton;
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button interactButton;
    [SerializeField] private Button interactAltButton;
    [SerializeField] private Button pauseButton;

    // key rebinding text
    [SerializeField] private TextMeshProUGUI moveUpText;
    [SerializeField] private TextMeshProUGUI moveDownText;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private TextMeshProUGUI moveRightText;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private TextMeshProUGUI interactAltText;
    [SerializeField] private TextMeshProUGUI pauseText;

    [SerializeField] private Transform pressToRebindKeyTransform;

    private Action onClosedButtonAction;

    private void Awake()
    {
        Instance = this;

        soundEffectButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.ChangeVolume();
            UpdateVisuals();
        });

        musicButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ChangeVolume();
            UpdateVisuals();
        });
        backButton.onClick.AddListener(() =>
        {
            onClosedButtonAction();
            Hide();
        });

        // key rebinding buttons
        moveUpButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.MoveUp); });
        moveDownButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.MoveDown); });
        moveLeftButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.MoveLeft); });
        moveRightButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.MoveRight); });
        interactButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.Interact); });
        interactAltButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.InteractAlt); });
        pauseButton.onClick.AddListener(() => { RebindingKey(GameInputs.Binding.Pause); });

    }


    private void Start()
    {
        KitchenGameManager.Instance.OnGameUnPaused += KitchenGameManager_OnGameUnPaused;
        UpdateVisuals();
        HidePresstoRebindKey();
        Hide();
    }

    private void KitchenGameManager_OnGameUnPaused(object sender, EventArgs e)
    {
        Hide();
    }

    private void UpdateVisuals()
    {
        soundEffectText.text = "SOUND EFFECT  " + Mathf.Round(SoundManager.Instance.GetVolume() * 10f);
        musicText.text = "MUSIC " + Mathf.Round(MusicManager.Instance.GetVolume() * 10f);

        //update text button key binding 
        pauseText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.Pause);
        moveUpText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveUp);
        moveDownText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveDown);
        moveLeftText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveLeft);
        moveRightText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveRight);
        interactText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.Interact);
        interactAltText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.InteractAlt);
    }

    private void RebindingKey(GameInputs.Binding binding)
    {
        ShowPresstoRebindKey();
        GameInputs.Instance.RebindBinding(binding, () =>
         {
             HidePresstoRebindKey(); UpdateVisuals();
         });
    }
    private void ShowPresstoRebindKey()
    {
        pressToRebindKeyTransform.gameObject.SetActive(true);
    }
    private void HidePresstoRebindKey()
    {
        pressToRebindKeyTransform.gameObject.SetActive(false);
    }
    public void Show(Action onClosedButtonAction)
    {
        this.onClosedButtonAction = onClosedButtonAction;
        gameObject.SetActive(true);
        soundEffectButton.Select();
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }



}
