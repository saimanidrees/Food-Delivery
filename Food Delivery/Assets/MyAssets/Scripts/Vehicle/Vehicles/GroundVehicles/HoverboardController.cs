using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverboardController : GroundVehicle
{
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
        base.HandleSteering();
    }
    public override void UpdateBehaviour()
    {
        base.UpdateBehaviour();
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
