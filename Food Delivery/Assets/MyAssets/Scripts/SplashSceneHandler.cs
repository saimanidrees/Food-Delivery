using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SplashSceneHandler : MonoBehaviour
{
    [SerializeField] string sceneNameTxt = "MainMenu";
    [SerializeField] float waitDuration = 3;
    [SerializeField] float startFillValue = 0f;
    [SerializeField] float targetFillValue = 0.5f;

    // Start is called before the first frame update
    void Start()
    {
        _ = SceneLoadManager.Instance.SetFakeLoadingPanel(startFillValue, targetFillValue, waitDuration, () =>
        {
            _ = SceneLoadManager.Instance.LoadSceneWithParameter(sceneNameTxt);
        });
    }
}
