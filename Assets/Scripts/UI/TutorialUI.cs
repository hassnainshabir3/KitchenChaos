using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyMoveUpText;
    [SerializeField] private TextMeshProUGUI keyMoveDownText;
    [SerializeField] private TextMeshProUGUI keyMoveLeftText;
    [SerializeField] private TextMeshProUGUI keyMoveRightText;
    [SerializeField] private TextMeshProUGUI keyMoveInteractText;
    [SerializeField] private TextMeshProUGUI keyMoveInteractAlternateText;
    [SerializeField] private TextMeshProUGUI keyMovePauseText;
    [SerializeField] private TextMeshProUGUI keyMoveGamepadInteractText;
    [SerializeField] private TextMeshProUGUI keyMoveGamepadInteractAlternateText;
    [SerializeField] private TextMeshProUGUI keyMoveGamepadPauseText;


    private void Start()
    {
        GameInputs.Instance.OnBindingRebind += GameInputs_OnBindingRebind;
        KitchenGameManager.Instance.OnStateChanged += KitchenGameManager_OnStateChanged;
        UpdateVisuals();
        Show();
    }

    private void KitchenGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (KitchenGameManager.Instance.IsCountDowntoStartActive())
        {
            Hide();
        }
    }

    private void GameInputs_OnBindingRebind(object sender, EventArgs e)
    {
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        keyMoveUpText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveUp);
        keyMoveDownText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveDown);
        keyMoveLeftText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveLeft);
        keyMoveRightText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.MoveRight);
        keyMoveInteractText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.Interact);
        keyMoveInteractAlternateText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.InteractAlt);
        keyMovePauseText.text = GameInputs.Instance.GetBindingText(GameInputs.Binding.Pause);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
