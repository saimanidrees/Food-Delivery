using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("<======References=======>")]
    public Camera mainCamera = null;
    [SerializeField] CinemachineFreeLook thirdPersonCamera;
    [SerializeField] CinemachineFreeLook vehicleThirdPersonCamera;
    [SerializeField] CinemachineFreeLook firstPersonCamera;
    //[SerializeField] CinemachineFreeLook vehicleFreeLookCamera;

    [Header("<======Debug/Testing=======>")]
    [SerializeField] CinemachineVirtualCameraBase currentVirtualCameraBase = null;
    public CinemachineCameraOffset thirdPersonCameraOffet;
    [SerializeField] Transform aimTargetTrans = null;
    [SerializeField] Action<CinemachineVirtualCameraBase> onCameraSwitch = null;

    public CinemachineFreeLook ThirPersonCamera => thirdPersonCamera;
    public CinemachineFreeLook VehicleThirdPersonCamera => vehicleThirdPersonCamera;
    public CinemachineFreeLook FirstPersonCamera => firstPersonCamera;
    //public CinemachineFreeLook VehicleFreeLookCamera => vehicleFreeLookCamera;
    public Action<CinemachineVirtualCameraBase> OnCameraSwitch { get => onCameraSwitch; set => onCameraSwitch = value; }

    public static CameraSwitcher Instance = null;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public Transform GetTarget()
    {
        return aimTargetTrans;
    }
    public void SwitchToThirdPersonCamera(Transform targetTrans)
    {
        SwitchCamera(targetTrans, thirdPersonCamera);
    }
    public void SwitchToFirstPersonCamera(Transform targetTrans)
    {
        SwitchCamera(targetTrans, firstPersonCamera);
    }
    public void SwitchToVehicleThirdPersonCamera(Transform targetTrans)
    {
        SwitchCamera(targetTrans, VehicleThirdPersonCamera);
    }
    //public void SwitchToVehicleCamera(Transform targetTrans)
    //{
    //    SwitchCamera(targetTrans, vehicleFreeLookCamera);
    //}
    void SwitchCamera(Transform targetTrans, CinemachineVirtualCameraBase _cinemachineVirtualCameraBase)
    {
        if (currentVirtualCameraBase)
        {
            currentVirtualCameraBase.Priority--;
        }
        currentVirtualCameraBase = _cinemachineVirtualCameraBase;
        currentVirtualCameraBase.Follow = targetTrans;
        currentVirtualCameraBase.LookAt = targetTrans;
        currentVirtualCameraBase.Priority++;
        onCameraSwitch?.Invoke(currentVirtualCameraBase);
    }

}
