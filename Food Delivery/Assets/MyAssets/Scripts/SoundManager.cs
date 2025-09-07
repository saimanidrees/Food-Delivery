using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public enum AudioClipName
{
    HideNUnHide,
    ObjectClick,
    FindItOutBackground,
    ObjectAddedInQueue,
    ObjectAddedInQueue2,
    WrongClick
}
public class SoundManager : MonoBehaviour
{
    [Header("=================References===============")]
    public AudioSource leftFootSFX = null;
    public AudioSource rightFootSFX = null;
    public AudioSource hurt1 = null;
    public AudioSource hurt2 = null;
    public AudioSource hurt3 = null;
    public AudioSource hurt4 = null;
    public AudioSource blueRoundPowerUp = null;
    public AudioSource eyeShootPowerUp = null;
    public AudioSource fireBallPowerUp = null;
    public AudioSource redBallThrowPowerUp = null;
    public AudioSource checkPoint = null;
    public AudioSource flyBtn = null;
    public AudioSource flyingLoop = null;
    public AudioSource keyboardTypingLoop = null;
    public AudioSource landSound = null;
    public AudioSource playerJump = null;
    public AudioSource weaponSwitch = null;
    public AudioSource zoomAimSound = null;
    public AudioSource gamWin = null;
    public AudioSource gamLose = null;
    public AudioSource fightSceneBG = null;
    public AudioSource gameplayBG = null;
    public AudioSource mainScreenBG = null;
    public AudioSource playerInCustomisationPanel = null;
    public AudioSource backOrCancelBtn = null;
    public AudioSource buttonClickInSettings = null;
    public AudioSource buttonClickInStore = null;
    public AudioSource buttonClickInCustomisation = null;
    public AudioSource buttonClickInModeOrLevelSelection = null;
    public AudioSource nextOrPlayBtn = null;
    public AudioSource selectionClick = null;
    public AudioSource sprintSoundLoop = null;
    public AudioSource bulletHitOnBody = null;
    public AudioSource bulletHitOnOtherObjects = null;
    public AudioSource lasetGunShootSFX = null;
    public AudioSource mobileRingingSFX = null;
    public AudioSource phoneTypeSFX = null;
    public AudioSource typePadSoundSFX = null;
    public AudioSource doorOpenSFX = null;
    public AudioSource doorCloseSFX = null;

    [Header("=================Variables===================")]
    public static SoundManager Instance = null;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.parent = null;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlayAudioSource(AudioSource _audioSource, bool isInloop = false, float delay = 0)
    {
        if (_audioSource)
        {
            StartCoroutine(PlayAudioSourceCoroutine(_audioSource, isInloop, delay));
        }
        else
        {
            //MyCustomLogs.Write("_audioSource == null");
        }
    }
    IEnumerator PlayAudioSourceCoroutine(AudioSource _audioSource, bool isInloop = false, float delay = 0)
    {
        yield return new WaitForSeconds(delay);
        _audioSource.Play();
        _audioSource.loop = isInloop;
        yield return null;
    }
    public void StopAudioSource(AudioSource _audioSource)
    {
        if (_audioSource)
        {
            _audioSource.Stop();
        }
    }
}
