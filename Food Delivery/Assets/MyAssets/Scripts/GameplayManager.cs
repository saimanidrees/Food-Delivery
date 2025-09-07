using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [SerializeField] Transform spawnPosTrans = null;
    public Transform SpawnPosTrans => spawnPosTrans;

    public static GameplayManager Instance = null;

    private void Awake()
    {
        if (Instance == null) Instance = this;

        Application.targetFrameRate = 60;
    }
    private IEnumerator Start()
    {
        yield return SceneLoadManager.Instance.CreateLoadGameAssets(2);

        yield return StartCoroutine(MyCharacterController.Instance.Initialize());
        yield return SceneLoadManager.Instance.CurrentAssetsLoaded("");

        yield return StartCoroutine(VehicleManager.Instance.Initialize());
        yield return SceneLoadManager.Instance.CurrentAssetsLoaded("");

        yield return null;
    }
}
