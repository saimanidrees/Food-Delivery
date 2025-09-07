using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BikeController : GroundVehicle
{
    [TitleGroup("Config"), SerializeField] Transform helperFrontWheelTrans = null;

    [TitleGroup("Tilt"), SerializeField] private AnimationCurve tiltCurveAngle;
    [TitleGroup("Tilt"), SerializeField] private float maxTiltAngle = 45;

    [TitleGroup("Wheelie"), SerializeField] private float maxWheelieAngle;
    [TitleGroup("Wheelie"), SerializeField] private float wheelieDuration;

    [TitleGroup("Debug"), SerializeField, ReadOnly] float tempSteerAngle = 0;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float speedForTurning = 0;
    [TitleGroup("Debug"), SerializeField, ReadOnly] bool startWheelie = false;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float currentWheelieTime = 0;
    [TitleGroup("Debug"), SerializeField, ReadOnly] private float angleLeftRight = 0;

    bool WheelieAvailable => currentWheelieTime < wheelieDuration;

    public override void Awake()
    {
        base.Awake();
    }
    public override void Start()
    {
        base.Start();
    }

    public override IEnumerator Initialize()
    {
        return base.Initialize();
    }

    public override void OnCollisionStay(Collision collision)
    {
        base.OnCollisionStay(collision);
    }

    public override void PlayerTakingThisVehicle()
    {
        base.PlayerTakingThisVehicle();
    }

    public override void SubscribeControls()
    {
        base.SubscribeControls();
    }

    public override void UnsubscribeConstrols()
    {
        base.UnsubscribeConstrols();
    }
    public override IEnumerator StartIgnition()
    {
        ControlsInputManager.Instance.onWheelie += OnWheelie;
        yield return StartCoroutine(base.StartIgnition());
    }
    public override IEnumerator StopIgnition()
    {
        ControlsInputManager.Instance.onWheelie -= OnWheelie;
        yield return StartCoroutine(base.StopIgnition());
    }
    void OnWheelie(InputAction.CallbackContext ctx)
    {
        if (ctx.started && WheelieAvailable)
        {
            startWheelie = true;
        }
        else
        {
            startWheelie = false;
        }
        Debug.Log("startWheelie = " + startWheelie);
    }
    public override void UpdateBehaviour()
    {
        base.UpdateBehaviour();
        speedForTurning = MathF.Round((new Vector2(RB.velocity.x, RB.velocity.z).magnitude) * 100) * 0.01f;
        //StabilizeBalance();
        Balance();
    }
    //public override void HandleSteering()
    //{
    //    float angleSteer = HandleTrans.localEulerAngles.y;
    //    HandleTrans.rotation = Quaternion.AngleAxis(CurrentSteerAngle - angleSteer, transform.up) * HandleTrans.rotation;
    //    HandPivotTrans.rotation = HandleTrans.rotation;

    //    foreach (var wheelDataKeyValue in WheelDataDict)
    //    {
    //        if (wheelDataKeyValue.Key == WheelPos.Front)
    //        {
    //            foreach (var wheelData in wheelDataKeyValue.Value)
    //            {
    //                wheelData.wheelGraphics.rotation = helperFrontWheelTrans.rotation;
    //                wheelData.wheelGraphics.SetPositionAndRotation(helperFrontWheelTrans.position,
    //                    Quaternion.FromToRotation(wheelData.wheelGraphics.right, HandleTrans.right) * wheelData.wheelGraphics.rotation);
    //            }
    //        }
    //    }

    //    base.HandleSteering();
    //}
    public override void HandleSteering()
    {
        float angleSteer = HandleTrans.localEulerAngles.y;
        HandleTrans.rotation = Quaternion.AngleAxis(CurrentSteerAngle - angleSteer, HandleTrans.transform.up) * HandleTrans.rotation;
        HandPivotTrans.rotation = HandleTrans.rotation;

        foreach (var wheelDataKeyValue in WheelDataDict)
        {
            if (wheelDataKeyValue.Key == WheelPos.Front)
            {
                foreach (var wheelData in wheelDataKeyValue.Value)
                {
                    wheelData.wheelGraphics.rotation = helperFrontWheelTrans.rotation;
                    wheelData.wheelGraphics.rotation = Quaternion.FromToRotation(wheelData.wheelGraphics.right, HandleTrans.right) * wheelData.wheelGraphics.rotation;
                    wheelData.wheelGraphics.position = helperFrontWheelTrans.position;
                }
            }
        }

        base.HandleSteering();
    }
    public override void UpdateSingleWheel(WheelData wheelData)
    {
        WheelCollider wheelCollider = wheelData.wheelCollider;
        Transform wheelTransform = wheelData.wheelGraphics;

        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);

        if (wheelData.wheelPosition == WheelPos.Front)
        {
            helperFrontWheelTrans.SetPositionAndRotation(pos, rot);
        }
        else
        {
            wheelTransform.rotation = rot;
            wheelTransform.position = pos;
        }
    }
    void Balance()
    {
        if (startWheelie)
        {
            currentWheelieTime += Time.fixedDeltaTime;

            startWheelie = WheelieAvailable;
        }
        else
        {
            currentWheelieTime -= Time.fixedDeltaTime;
            currentWheelieTime = Mathf.Clamp(currentWheelieTime, 0, wheelieDuration);
        }


        angleLeftRight = tiltCurveAngle.Evaluate(speedForTurning) * HorizontalInput;

        float angleX;
        if (CurrentSpeed > 20 && startWheelie)
        {
            //angleLeftRight *= 0.5f;
            angleX = -maxWheelieAngle;
            RB.AddForce(transform.forward * 10, ForceMode.Impulse);
        }
        else
        {
            angleX = transform.eulerAngles.x;
        }

        Vector3 directLeftRight = Quaternion.AngleAxis(-angleLeftRight, transform.forward) * Vector3.up;
        Vector3 dirForwardBack = Quaternion.AngleAxis(angleX, transform.right) * directLeftRight;
        Vector3 axisFromRotate = Vector3.Cross(transform.up, dirForwardBack);
        Vector3 torqueForce = 50 * axisFromRotate.magnitude * axisFromRotate.normalized;

        torqueForce.x *= 0.4f;
        torqueForce.z *= 0.4f;

        torqueForce -= RB.angularVelocity;
        RB.AddTorque(0.02f * RB.mass * torqueForce, ForceMode.Impulse);

        Debug.DrawLine(transform.position, transform.position + directLeftRight * 1.2f, Color.red);
    }
    public override void TakeVehicleControls(MyCharacterController _myCharacterController, CharacterRigHandler characterRigHandler)
    {
        GameplayUIManager.Instance.SetBikeControls(true);
        base.TakeVehicleControls(_myCharacterController, characterRigHandler);
    }

    public override void ReleaseVehicleControls()
    {
        GameplayUIManager.Instance.SetBikeControls(false);
        base.ReleaseVehicleControls();
    }
    public override void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingInsideVehicleComplete, bool skipTransition = false)
    {
        onStartEnteringVehicle?.Invoke();
        onStartEnteringVehicle = null;
        playerTrans.SetParent(VehicleSeatInfoBase.VehicleSeatPosTrans);

        if (skipTransition)
        {
            playerTrans.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingInsideVehicleComplete);
        }
        else
        {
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
        playerTrans.SetPositionAndRotation(gettingOutPos, Quaternion.LookRotation(VehicleCornersTransList[^1].forward));
        base.ExitingVehicle(playerTrans, startExitingVehicle, exitingVehicleCompelted);
        //playerTrans.DORotate(VehicleCornersTransList[^1].forward, 1);
        //playerTrans.DOJump(gettingOutPos, 1, 1, 0.75f).SetEase(Ease.Linear).OnComplete(() =>
        //{
        //    base.ExitingVehicle(playerTrans, startExitingVehicle, exitingVehicleCompelted);
        //});
    }
    public override void SetForFirstPerson()
    {
        CameraSwitcher.Instance.SwitchToFirstPersonCamera(FirstPersonCameraPosTrans);

        base.SetForFirstPerson();
    }
    public override void SetForThirdPerson()
    {
        CameraSwitcher.Instance.SwitchToThirdPersonCamera(ThirdPersonCameraPosTrans);
        base.SetForThirdPerson();
    }

    public override void AddRequiredComponentsAndSetReferences()
    {
        Keyframe[] keys = tiltCurveAngle.keys;

        if (keys.Length < 2)
        {
            keys = new Keyframe[2];
        }

        keys[0].time = 0;
        keys[0].value = 0;

        keys[1].time = MaxSpeed;
        keys[1].value = maxTiltAngle;

        tiltCurveAngle.keys = keys; // IMPORTANT: Apply the modified keys back to the curve

        base.AddRequiredComponentsAndSetReferences();
    }
}
