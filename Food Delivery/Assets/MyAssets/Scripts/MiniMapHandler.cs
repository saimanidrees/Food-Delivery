using MTAssets.EasyMinimapSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapHandler : MonoBehaviour
{
    [SerializeField] MinimapRenderer minimapRenderer;
    [SerializeField] GameObject miniMapObj = null;

    public static MiniMapHandler Instance = null;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    public void SetMiniMap(bool state, MinimapCamera minimapCamera = null)
    {
        if (minimapRenderer)
        {
            minimapRenderer.minimapCameraToShow = minimapCamera;
            minimapRenderer.gameObject.SetActive(true);
        }
        if (miniMapObj)
            miniMapObj.SetActive(state);
    }
    public void AddHighlightItem(MinimapItem minimapItem)
    {
        if (minimapRenderer)
            minimapRenderer.AddMinimapItemToBeHighlighted(minimapItem);
    }
    public void RemoveHighItem(MinimapItem minimapItem)
    {
        if (minimapRenderer)
            minimapRenderer.RemoveMinimapItemOfHighlight(minimapItem);
    }
}
