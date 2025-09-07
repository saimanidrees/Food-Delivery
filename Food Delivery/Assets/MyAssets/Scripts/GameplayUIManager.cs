using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayUIManager : MonoBehaviour
{
    public static GameplayUIManager Instance = null;

    [TitleGroup("Refs"), SerializeField] Transform enterVehicleBtnTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform playerControlsTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform vehicleControlsTrans = null;
    [TitleGroup("Refs"), SerializeField] Transform bikeControlsTrans = null;

    [TitleGroup("VehicleSelection"), SerializeField] VehicleSelection vehicleSelection = null;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    #region PlayerItneraction
    public void SetVehicleEnterBtn(bool state, bool showRewardedVideo)
    {
        enterVehicleBtnTrans.localScale = state ? Vector3.one : Vector3.zero;
    }
    public void SetCharacterControls(bool state)
    {
        playerControlsTrans.localScale = state ? Vector3.one : Vector3.zero;
    }
    public void SetVehicleControls(bool state)
    {
        vehicleControlsTrans.localScale = state ? Vector3.one : Vector3.zero;
    }
    public void SetBikeControls(bool state)
    {
        bikeControlsTrans.localScale = state ? Vector3.one : Vector3.zero;
    }
    #endregion

    #region Gameplay

    public void UpdateVehicleSelection(List<VehicleBase> vehicleBaseList)
    {
        vehicleSelection.UpdateItems(vehicleBaseList);
    }
    public void OpenVehicleSelection()
    {
        vehicleSelection.Open();
    }

    #endregion
}
