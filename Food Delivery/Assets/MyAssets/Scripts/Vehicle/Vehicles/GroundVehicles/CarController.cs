using DG.Tweening;
using Gley.TrafficSystem;
using Gley.TrafficSystem.Internal;
using MTAssets.EasyMinimapSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Gley.TrafficSystem.Internal.Wheel;

[RequireComponent(typeof(VehicleGearBoxHandler), typeof(VehicleSoundHandler), typeof(VehicleDriftHandler))]
public class CarController : GroundVehicle
{
    [Header("<=========CarController========>")]
    [Header("<=========References========>")]
    [SerializeField] Transform doorTrans = null;
    //[SerializeField] Transform handleTrans = null;

    [Header("<=========Variables========>")]
    [SerializeField] float openDoorAngle = 50;


    public override void Awake()
    {
        base.Awake();
    }
    public override IEnumerator Initialize()
    {
        yield return StartCoroutine(base.Initialize());
    }

    public override IEnumerator StartIgnition()
    {
        yield return StartCoroutine(base.StartIgnition());
    }
    public override IEnumerator StopIgnition()
    {
        yield return StartCoroutine(base.StopIgnition());
    }
    public override void UpdateBehaviour()
    {
        base.UpdateBehaviour();
    }

    public override void HandleSteering()
    {
        HandleTrans.localRotation = Quaternion.Euler(HandleTrans.localEulerAngles.x, HandleTrans.localEulerAngles.y, -CurrentSteerAngle);
        base.HandleSteering();
    }
    public override void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingComplete, bool skipTransition = false)
    {
        if (skipTransition)
        {
            onStartEnteringVehicle?.Invoke();
            onStartEnteringVehicle = null;
            base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingComplete);
        }
        else
        {
            onStartEnteringVehicle?.Invoke();
            onStartEnteringVehicle = null;
            OpenDoor(() =>
            {
                playerTrans.SetParent(VehicleSeatInfoBase.VehicleSeatPosTrans);
                playerTrans.DOLocalRotate(Vector3.zero, 0.5f);
                playerTrans.DOLocalMove(Vector3.zero, 1).
                //SetDelay(0.5f).
                OnComplete(() =>
                {
                    CloseDoor(() =>
                    {
                        base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingComplete);
                    });
                });
            });

        }

    }
    public override void ExitingVehicle(Transform playerTrans, Action onStartExitingVehicle, Action onExitVehicleCompleted)
    {
        ReleaseVehicleControls();
        OpenDoor(() =>
        {
            onStartExitingVehicle.Invoke();
            onStartExitingVehicle = null;
            Vector3 gettingOutPos = VehicleCornersTransList[^1].position;
            playerTrans.DORotateQuaternion(transform.rotation, 1);
            playerTrans.DOMove(gettingOutPos, 1).OnComplete(() =>
            {
                CloseDoor(null);
                base.ExitingVehicle(playerTrans, onStartExitingVehicle, onExitVehicleCompleted);
            });
        });
    }
    public void OpenDoor(Action onDoorOpened)
    {
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.doorOpenSFX);
        doorTrans.DOLocalRotate(Vector3.up * openDoorAngle, 0.5f).OnComplete(() =>
        {
            onDoorOpened?.Invoke();
        });
    }
    public void CloseDoor(Action onCloseDoor)
    {
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.doorCloseSFX);
        doorTrans.DOLocalRotate(Vector3.zero, 0.25f).OnComplete(() =>
        {
            onCloseDoor?.Invoke();
        });
    }
    public override void SetForFirstPerson()
    {
        CameraSwitcher.Instance.SwitchToFirstPersonCamera(FirstPersonCameraPosTrans);
        base.SetForFirstPerson();
    }
    public override void SetForThirdPerson()
    {
        CameraSwitcher.Instance.SwitchToVehicleThirdPersonCamera(ThirdPersonCameraPosTrans);
        base.SetForThirdPerson();
    }
    public override void AddRequiredComponentsAndSetReferences()
    {
        VehicleType = VehicleType.Car;
        base.AddRequiredComponentsAndSetReferences();
    }
}
