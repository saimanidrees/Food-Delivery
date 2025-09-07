using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScootyController : GroundVehicle
{
    [Header("<=====Scooty=======>")]
    [Header("<=====References=======>")]
    [SerializeField] Transform handleTrans = null;
    [Header("<=====Balance=======>")]
    [SerializeField] private float balanceStrength = 100f;
    [Header("<=====Debug/Testing=======>")]
    [SerializeField] float tempSteerAngle = 0;
    public override void Awake()
    {
        base.Awake();
    }
    public override IEnumerator StartIgnition()
    {
        yield return StartCoroutine(base.StartIgnition());
    }
    public override IEnumerator StopIgnition()
    {
        yield return StartCoroutine(base.StopIgnition());
    }
    public override void HandleSteering()
    {
        tempSteerAngle = Mathf.Lerp(tempSteerAngle, HorizontalInput * VehicleInfoSO.steerAngle, SmoothSteerRate * Time.deltaTime);
        handleTrans.localRotation = Quaternion.Euler(handleTrans.localEulerAngles.x, tempSteerAngle, handleTrans.localEulerAngles.z);
        base.HandleSteering();
    }
    public override void UpdateBehaviour()
    {
        base.UpdateBehaviour();
        StabilizeBalance();
    }
    private void StabilizeBalance()
    {
        Vector3 upDirection = transform.up;
        Vector3 worldUp = Vector3.up;

        // Cross product gives axis of tilt, multiply for torque strength
        Vector3 tiltAxis = Vector3.Cross(upDirection, worldUp);
        RB.AddTorque(balanceStrength * Time.fixedDeltaTime * tiltAxis, ForceMode.VelocityChange);
    }
    public override void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingInsideVehicleComplete, bool skipTransition = false)
    {
        if (skipTransition)
        {
            onStartEnteringVehicle?.Invoke();
            onStartEnteringVehicle = null;
            base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingInsideVehicleComplete);
        }
        else
        {
            onStartEnteringVehicle?.Invoke();
            onStartEnteringVehicle = null;
            playerTrans.SetParent(VehicleSeatInfoBase.VehicleSeatPosTrans);
            playerTrans.DORotate(Vector3.zero, 0.5f);
            playerTrans.DOLocalJump(Vector3.zero, 1, 1, 0.75f).SetEase(Ease.Linear).OnComplete(() =>
            {
                base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingInsideVehicleComplete);
            });
        }



    }
    public override void ExitingVehicle(Transform playerTrans, Action startExitingVehicle, Action exitingVehicleCompelted)
    {
        ReleaseVehicleControls();
        startExitingVehicle.Invoke();
        startExitingVehicle = null;
        Vector3 gettingOutPos = VehicleCornersTransList[^1].position;
        playerTrans.DORotate(VehicleCornersTransList[^1].forward, 1);
        playerTrans.DOJump(gettingOutPos, 1, 1, 0.75f).SetEase(Ease.Linear).OnComplete(() =>
        {
            base.ExitingVehicle(playerTrans, startExitingVehicle, exitingVehicleCompelted);
        });
    }
}
