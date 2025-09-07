using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DistantObjectiveDisplayer : MonoBehaviour
{
    [Header("<=====References======>")]
    [SerializeField] RectTransform arrowTrans = null;
    [SerializeField] RectTransform rectTrans = null;
    [SerializeField] Image objectiveImg = null;
    [SerializeField] Text distanceTxt = null;
    public ObjectToPool objectToPool = null;

    [Header("<=====Variables======>")]
    [SerializeField] float targetPosYOffset = 2f;
    [SerializeField] float screenEdgeOffset = 50f;
    [SerializeField] float topScreenOffset = 150f;     // <- new
    [SerializeField] float bottomScreenOffset = 50f;   // <- new

    [Header("<=====Debug/Testing======>")]
    [SerializeField] Transform targetTrans = null;
    [SerializeField] Transform playerTrans = null;
    [SerializeField] Camera mainCamera = null;

    public void Setup(Sprite _sprite, Transform _targetTrans, Transform _sourceTrans)
    {
        objectiveImg.sprite = _sprite;
        targetTrans = _targetTrans;
        playerTrans = _sourceTrans;
        mainCamera = CameraSwitcher.Instance.mainCamera;
        StartCoroutine(UpdateObjectiveDistanceAndPos());
    }

    IEnumerator UpdateObjectiveDistanceAndPos()
    {
        // Define center-screen rectangle (center half of the screen)
        float minX = Screen.width * 0.3f;
        float maxX = Screen.width * 0.7f;
        float minY = Screen.height * 0.25f;
        float maxY = Screen.height * 0.75f;

        while (isActiveAndEnabled)
        {
            float distance = Vector3.Distance(targetTrans.position, playerTrans.position);
            distanceTxt.text = distance.ToString("00") + "m";
            //MyCustomLogs.Write("UpdateObjectiveDistanceAndPos()=> distance = " + distance);

            Vector3 targetWorldPos = targetTrans.position + Vector3.up * targetPosYOffset;
            Vector3 screenPos = mainCamera.WorldToScreenPoint(targetWorldPos);

            bool isBehind = screenPos.z < 0;

            bool isInsideCenterArea = !isBehind &&
                                      screenPos.x >= minX && screenPos.x <= maxX &&
                                      screenPos.y >= minY && screenPos.y <= maxY;

            if (isInsideCenterArea)
            {
                arrowTrans.gameObject.SetActive(false);
                screenPos.z = 0;
                rectTrans.position = screenPos;
                rectTrans.rotation = Quaternion.identity;
            }
            else
            {
                arrowTrans.gameObject.SetActive(true);

                Vector3 screenCenter = new Vector3(Screen.width, Screen.height, 0) / 2f;
                Vector3 direction = (screenPos - screenCenter).normalized;

                if (isBehind)
                {
                    direction = -direction;
                }

                // Clamp with top and bottom offset
                Vector3 clampedScreenPos = screenCenter + direction * ((Mathf.Min(Screen.width, Screen.height) / 2f) - screenEdgeOffset);
                clampedScreenPos.x = Mathf.Clamp(clampedScreenPos.x, screenEdgeOffset, Screen.width - screenEdgeOffset);
                clampedScreenPos.y = Mathf.Clamp(clampedScreenPos.y, bottomScreenOffset, Screen.height - topScreenOffset);
                clampedScreenPos.z = 0;

                rectTrans.position = clampedScreenPos;

                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                arrowTrans.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
            }

            yield return null;
        }
    }

    public void ReturnToPool()
    {
        objectToPool.ReturnToPool();
    }
}
