using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class ObjectiveCutScene : MonoBehaviour
{
    [Header("<======Events========>")]
    [SerializeField] UnityEvent onComplete = null;

    [Header("<======Debug/Testing========>")]
    [SerializeField] PlayableDirector playableDirector = null;
    [SerializeField] int duration = 0;
    [SerializeField] float currentTime = 0;
    //[SerializeField] bool playerWasActiveInHierarcy = false;

    private void Awake()
    {
        playableDirector = GetComponent<PlayableDirector>();
        duration = (int)playableDirector.duration;
        //playerWasActiveInHierarcy = GameplayManager.Instance.currentMyCharacterController.gameObject.activeInHierarchy;
    }
    private void OnEnable()
    {
        StartCoroutine(nameof(CutSceneDurationCoroutine));
    }
    private void OnDisable()
    {
        StopCoroutine(nameof(CutSceneDurationCoroutine));
    }

    IEnumerator CutSceneDurationCoroutine()
    {
        CutSceneStarted();

        while (currentTime < duration)
        {
            yield return new WaitForSeconds(0.5f);
            currentTime += 0.5f;
        }
        CutSceneEnded();
    }
    public void CutSceneStarted()
    {
        SoundManager.Instance.StopAudioSource(SoundManager.Instance.gameplayBG);

        //if (playerWasActiveInHierarcy)
        //{
        //    GameplayManager.Instance.currentMyCharacterController.gameObject.SetActive(false);
        //}
        //GameplayManager.Instance.SetUI(false);
    }
    public void CutSceneEnded()
    {
        //GameplayManager.Instance.SetUI(true);
        SoundManager.Instance.PlayAudioSource(SoundManager.Instance.gameplayBG, true);
        //if (playerWasActiveInHierarcy)
        //{
        //    GameplayManager.Instance.currentMyCharacterController.gameObject.SetActive(true);
        //}

        onComplete?.Invoke();
    }
    public void SkipCutSceneBtn()
    {
        SoundManager.Instance.PlayAudioSource(SoundManager.Instance.selectionClick);
        //if (GSF_AdsManager.IsRewardedVideoAvailable())
        //{
        //    GSF_AdsManager.ShowRewardedVideo(() =>
        //    {
        //        playableDirector.Stop();
        //        currentTime = duration;
        //    });
        //}
    }
}
