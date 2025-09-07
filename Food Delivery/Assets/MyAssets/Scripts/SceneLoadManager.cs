using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum SceneType
{
    Consent,
    Splash,
    MainMenu,
    GamePlay
}
public class SceneLoadManager : MonoBehaviour
{
    [TabGroup("LoadingInfo"), SerializeField] GameObject panelObj = null;
    [TabGroup("LoadingInfo"), SerializeField] Text progressText = null;
    [TabGroup("LoadingInfo"), SerializeField] Image fillImage = null;

    [TabGroup("LoadGameAssets"), SerializeField] Text loadingGameAssetsText = null;
    [TabGroup("LoadGameAssets"), SerializeField, ReadOnly] int totalAssetsToLoad = 0;
    [TabGroup("LoadGameAssets"), SerializeField, ReadOnly] int currentAssetToLoad = 0;
    [TabGroup("LoadGameAssets"), SerializeField, ReadOnly] float startFillValue;

    public static SceneLoadManager Instance = null;
    private void Awake()
    {
        if (Instance == null)
        {
            transform.parent = null;
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        panelObj.SetActive(true);
        AudioListener.pause = false;
    }
    public async Task CreateLoadGameAssets(int _totalAssetsToLoad)
    {
        startFillValue = fillImage.fillAmount;
        _ = SetFakeLoadingPanel(true);
        currentAssetToLoad = 0;
        totalAssetsToLoad = _totalAssetsToLoad;
        await Task.Yield();
    }
    public async Task CurrentAssetsLoaded(string str)
    {
        currentAssetToLoad++;
        if (loadingGameAssetsText)
        {
            loadingGameAssetsText.text = "Loading: " + str;
        }

        float percent = startFillValue + ((float)currentAssetToLoad / (float)totalAssetsToLoad) * startFillValue;

        if (progressText)
            progressText.text = $"{Mathf.FloorToInt(percent * 100):D2}%";

        await SetFakeLoadingPanel(fillImage.fillAmount, percent, 0.2f);

        if (currentAssetToLoad == totalAssetsToLoad)
        {
            await SetFakeLoadingPanel(false, 1);
        }

        await Task.Yield();
    }
    public async Task SetFakeLoadingPanel(bool state = false, float delay = 0)
    {
        await Task.Delay((int)(delay * 1000));

        panelObj.SetActive(state);

    }
    public async Task SetFakeLoadingPanel(float startValue, float endValue, float duration, Action onComplete = null)
    {
        fillImage.fillAmount = startValue;
        panelObj.SetActive(true);
        fillImage.DOFillAmount(endValue, duration).OnUpdate(() =>
        {
            int value = (int)(fillImage.fillAmount * 100);
            progressText.text = $"{value}%";
        }).
        OnComplete(() =>
        {
            onComplete?.Invoke();
        });
        await Task.Delay((int)(duration * 1000));
    }
    public async Task LoadSceneWithEnum(SceneType sceneType, float delay = 0)
    {
        await Task.Delay((int)delay * 1000);
        await LoadSceneWithParameter(sceneType.ToString());
    }
    public async Task LoadSceneWithParameter(string name)
    {
        int buildIndex = GetBuildIndexBySceneName(name);
        await LoadSceneWithIndexCoroutine(buildIndex);
    }
    public int GetBuildIndexBySceneName(string sceneName)
    {
        // Iterate through the scenes in build settings
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            // Get the scene path (name) at the current build index
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);

            // Extract the scene name from the scene path
            string extractedSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);

            // Check if the extracted scene name matches the specified scene name
            if (extractedSceneName.Equals(sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                // Return the build index if the scene names match
                return i;
            }
        }

        // Return -1 if the scene name was not found in build settings
        return -1;
    }
    public bool CheckIfLevelSceneAvailable(int levelIndex)
    {
        string sceneName = "Level " + (levelIndex);
        int index = GetBuildIndexBySceneName(sceneName);

        return index != -1;
    }
    public async Task LoadSceneWithIndexCoroutine(int index, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
    {
        AudioListener.pause = true;
        fillImage.fillAmount = 0;
        if (progressText)
        {
            progressText.text = "00%";
        }
        panelObj.SetActive(true);

        DOTween.KillAll();


        AsyncOperation asyncOp = SceneManager.LoadSceneAsync(index, loadSceneMode);
        asyncOp.allowSceneActivation = false;

        while (asyncOp.progress < 0.9f)
        {
            float visualProgress = Mathf.Clamp01(asyncOp.progress / 0.9f); // normalize 0–0.9 to 0–1
            float fill = visualProgress * 0.5f;

            if (fillImage)
                fillImage.fillAmount = fill;

            if (progressText)
                progressText.text = $"{Mathf.FloorToInt(fill * 100):D2}%";

            await Task.Yield();
        }
        fillImage.fillAmount = 0.5f;

        await Task.Delay(300); // small pause for smoothness (optional)
        asyncOp.allowSceneActivation = true;
        await Task.Yield();
    }

}
