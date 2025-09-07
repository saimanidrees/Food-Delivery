using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DistantObjective : MonoBehaviour
{
    [Header("<======References=======>")]
    [SerializeField] Sprite sprite = null;
    [Header("<======Debug/Testing=======>")]
    [SerializeField] DistantObjectiveDisplayer distantObjectiveDisplayer = null;
    [SerializeField] bool isInitiale = false;
    private void Start()
    {
        //distantObjectiveDisplayer = GameplayUIManager.Instance.GetDistantObjectiveDisplayer();
        distantObjectiveDisplayer.Setup(sprite, transform, MyCharacterController.Instance.transform);
        isInitiale = true;
    }
    private void OnEnable()
    {
        if (isInitiale)
        {
            //distantObjectiveDisplayer = GameplayUIManager.Instance.GetDistantObjectiveDisplayer();
            distantObjectiveDisplayer.Setup(sprite, transform, MyCharacterController.Instance.transform);
        }
    }
    private void OnDisable()
    {
        if (distantObjectiveDisplayer)
        {
            //GameplayUIManager.Instance.ReturningDistantObjectiveDisplayer(distantObjectiveDisplayer);
        }
    }
}
