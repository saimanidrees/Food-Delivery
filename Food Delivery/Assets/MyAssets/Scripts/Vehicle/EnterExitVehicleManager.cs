using Gley.TrafficSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class EnterExitVehicleManager : MonoBehaviour
{
    [Header("<=======Events========>")]
    Action<EnterVehicleComponent> onEnterVehicle = null;
    Action<EnterVehicleComponent> onExitVehicle = null;

    [Header("<=========Debug/Testing==========>")]
    [SerializeField] EnterVehicleComponent currentEnterVehicleComponent = null;
    public VehicleBase CurrentVehicleBase => currentEnterVehicleComponent ? currentEnterVehicleComponent.vehicleBase : null;
    public static EnterExitVehicleManager Instance = null;
    //[SerializeField] bool enterVehicleWithRewardedVideo = false;

    public Action<EnterVehicleComponent> OnEnterVehicleEvent { get => onEnterVehicle; set => onEnterVehicle = value; }
    public Action<EnterVehicleComponent> OnExitVehicleEvent { get => onExitVehicle; set => onExitVehicle = value; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        ControlsInputManager.Instance.onEnterVehicle += OnEnterVehicle;
        ControlsInputManager.Instance.onExitVehicle += OnExitVehicle;
    }
    void OnEnterVehicle(InputAction.CallbackContext ctx)
    {
        if (ctx.started && CurrentVehicleBase)
        {
            //if (enterVehicleWithRewardedVideo)
            //{
            //    //if (GSF_AdsManager.IsRewardedVideoAvailable())
            //    //{
            //    //    GSF_AdsManager.ShowRewardedVideo(() =>
            //    //    {
            //    //        EnterVehicle();
            //    //    });
            //    //}
            //    //else
            //    //{
            //    //    GameplayUIManager.Instance.ShowNoVideoPanel();
            //    //}
            //}
            //else
            //{
            //    EnterVehicle();
            //}
            EnterVehicle();
        }
    }
    void EnterVehicle()
    {
        onEnterVehicle?.Invoke(currentEnterVehicleComponent);

        //string str = $"sh_enter_vehicle_{CurrentVehicleBase.VehicleSpawnedType}_{CurrentVehicleBase.VehicleInfoSO.vehicleName}";
        //FirebaseAnalytics.Event(str, "sh_gameplay");
    }
    void OnExitVehicle(InputAction.CallbackContext ctx)
    {
        if (ctx.started && currentEnterVehicleComponent)
        {
            if (CurrentVehicleBase)
            {
                //int vehicleIndex = API.GetVehicleIndex(CurrentVehicleBase.gameObject);
                //if (vehicleIndex != -1)
                //{
                //    //API.AddExcludedVehicleToSystem(vehicleIndex);
                //    //API.AddVehicleControl(vehicleIndex);
                //    //CurrentVehicleBase.SetWheelColliders(false);
                //}
            }
            //CurrentVehicleBase.vehicleComponent.frontTrigger.gameObject.SetActive(true);

            onExitVehicle?.Invoke(currentEnterVehicleComponent);
        }
    }
    public void VehicleDetected(EnterVehicleComponent enterVehicleComponenty)
    {
        if (enterVehicleComponenty)
            Debug.Log("enterVehicleComponenty = " + enterVehicleComponenty.gameObject.name);
        if (currentEnterVehicleComponent != enterVehicleComponenty)
        {
            currentEnterVehicleComponent = enterVehicleComponenty;

            //bool showRewardedVideo = false;

            if (currentEnterVehicleComponent)
            {
                //if (CurrentVehicleBase.VehicleSpawnedType == VehicleSpawnedType.CheatCode)
                //{
                //    //if (RemoteConfigManager.Instance)
                //    //{
                //    //    showRewardedVideo = RemoteConfigManager.Instance.GetRemoteConfigBoolValue(AD_Placeholders.ShowAdOnCheatCodeVehicle);
                //    //}
                //}
                //else if (CurrentVehicleBase.VehicleSpawnedType == VehicleSpawnedType.Traffic)
                //{
                //    showRewardedVideo = false;
                //}
            }
            //enterVehicleWithRewardedVideo = showRewardedVideo;
            GameplayUIManager.Instance.SetVehicleEnterBtn(currentEnterVehicleComponent != null, false);
        }
    }
}
