using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectVolume";

    public static SoundManager Instance { get; private set; }


    [SerializeField] private AudioClipsRefsSO audioClipsRefsSO;


    private float volume = 1f;


    private void Awake()
    {
        Instance = this;
        volume = PlayerPrefs.GetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, 1f);
    }
    private void Start()
    {

        DeliveryManager.Instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess_Sound;
        DeliveryManager.Instance.OnRecipeFailed += DeliveryManager_OnRecipeFailed_Sound;
        TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyObjectTrashed;
        BaseCounter.OnDropSomething += BaseCounter_OnDropSomething;
        Player.Instance.OnPickSomething += Player_OnPickSomething;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;

    }

    private void TrashCounter_OnAnyObjectTrashed(object sender, EventArgs e)
    {

        TrashCounter trashCounter = sender as TrashCounter;
        PlaySound(audioClipsRefsSO._trash, trashCounter.transform.position);
    }

    private void BaseCounter_OnDropSomething(object sender, EventArgs e)
    {

        BaseCounter baseCounter = sender as BaseCounter;
        PlaySound(audioClipsRefsSO._objectDrop, baseCounter.transform.position);
    }

    private void Player_OnPickSomething(object sender, EventArgs e)
    {
        PlaySound(audioClipsRefsSO._objectPickUp, Player.Instance.transform.position);

    }

    private void CuttingCounter_OnAnyCut(object sender, EventArgs e)
    {
        CuttingCounter cuttingCounter = sender as CuttingCounter;
        PlaySound(audioClipsRefsSO._chop, cuttingCounter.transform.position);
    }

    private void DeliveryManager_OnRecipeFailed_Sound(object sender, EventArgs e)
    {
        DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
        PlaySound(audioClipsRefsSO._deliveryFalied, deliveryCounter.transform.position);
    }

    private void DeliveryManager_OnRecipeSuccess_Sound(object sender, EventArgs e)
    {
        DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
        PlaySound(audioClipsRefsSO._deliverySuccess, deliveryCounter.transform.position);

    }

    private void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1f)
    {
        PlaySound(audioClipArray[UnityEngine.Random.Range(0, audioClipArray.Length)], position, volume);
    }
    private void PlaySound(AudioClip audioClip, Vector3 position, float volume)
    {

        AudioSource.PlayClipAtPoint(audioClip, position, volume);
    }
    public void PlayFootStepSound(Vector3 position, float volumeMultiplier)
    {
        PlaySound(audioClipsRefsSO._footstep, position, volumeMultiplier * volume);
    }
    public void PlayCountDownSound()
    {
        PlaySound(audioClipsRefsSO._warning, Vector3.zero);
    }
    public void PlayWarningSound(Vector3 position)
    {
        PlaySound(audioClipsRefsSO._warning, position);
    }


    public void ChangeVolume()
    {
        volume += .1f;
        if (volume > 1f)
        {
            volume = 0f;
        }
        PlayerPrefs.SetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, volume);
        PlayerPrefs.Save();
    }
    public float GetVolume()
    {
        return volume;
    }
}
