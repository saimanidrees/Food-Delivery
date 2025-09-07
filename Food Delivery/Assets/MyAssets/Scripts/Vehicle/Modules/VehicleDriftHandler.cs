using Gley.TrafficSystem.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Gley.TrafficSystem.Internal.Wheel;

public class VehicleDriftHandler : GroundVehicleModuleBase
{
    [Header("<=====DriftValues======>")]
    [SerializeField] float targetSideWaysFrictionStiffness = 0.5f;
    [SerializeField] float targetSideWaysFrictionStiffnessTransitionValue = 100;
    [SerializeField] float defaulSideWaysFrictionStiffnessTransitionValue = 10;

    [Header("<=====DetectSlip======>")]
    [SerializeField] float slipDetectOffset = 0.4f;

    [Header("<=====AngularVelocity======>")]
    [SerializeField] float maxAngularVelocityTransition = 7.52f; // You can tweak this

    [Header("<=====Debug/Testing======>")]
    [SerializeField] GroundVehicle groundVehicle = null;
    [SerializeField] VehicleSoundHandler vehicleSoundHandler = null;
    [SerializeField] float defaultSideWaysFrictionStiffness = 0;
    bool IsBraking { get => groundVehicle.IsBraking; set => groundVehicle.IsBraking = value; }
    List<WheelData> _WheelData(WheelPos side) => groundVehicle.WheelDataDict[side];
    Dictionary<WheelPos, List<WheelData>> WheelDataDict => groundVehicle.WheelDataDict;
    Rigidbody RB => groundVehicle.RB;
    float CurrentSpeed => groundVehicle.CurrentSpeed;
    float VerticalInput => groundVehicle.VerticalInput;
    float HorizontalInput => groundVehicle.HorizontalInput;
    VehicleInfoSO _VehicleInfoSO => groundVehicle.VehicleInfoSO;

    public override void Awake()
    {
        isInitialize = false;
        base.Awake();
    }
    public override IEnumerator Initialize()
    {
        defaultSideWaysFrictionStiffness = _WheelData(WheelPos.Back)[0].wheelCollider.sidewaysFriction.stiffness;
        yield return StartCoroutine(base.Initialize());
    }
    public void OnBreakesApplied(InputAction.CallbackContext ctx)
    {
        Debug.Log("OnBreakesApplied");

        if (ctx.started)
        {
            Debug.Log("IsBraking = true");
            IsBraking = true;
        }
        else if (ctx.canceled)
        {
            Debug.Log("IsBraking = false");
            IsBraking = false;
        }
    }
    public override void SetForDrive(bool value)
    {
        //GameplayUIManager.Instance.SetHandBrakeBtn(value);

        if (value)
        {
            if (isInitialize)
            {
                foreach (var keyValue in groundVehicle.WheelDataDict)
                {
                    foreach (var wheel in keyValue.Value)
                    {
                        wheel.tyreTrailRenderer.gameObject.SetActive(true);
                    }
                }

                StartCoroutine(DetectSlip());
                if (VehicleModuleType == VehicleModuleType.DriftHandler)
                    Debug.Log("VehicleModuleType = " + VehicleModuleType);

                ControlsInputManager.Instance.onBrake += OnBreakesApplied;
                //StartCoroutine(ControlAngularVelocity());
            }
        }
        else
        {
            ControlsInputManager.Instance.onBrake -= OnBreakesApplied;

            foreach (var keyValue in groundVehicle.WheelDataDict)
            {
                foreach (var wheel in keyValue.Value)
                {
                    wheel.tyreTrailRenderer.gameObject.SetActive(false);
                }
            }
        }


        base.SetForDrive(value);
    }
    private void FixedUpdate()
    {
        ApplyBrakes();
        HandleDrift();
    }
    private void ApplyBrakes()
    {
        float dirValue = Vector3.Dot(RB.velocity, transform.forward);
        float speed = RB.velocity.magnitude;

        bool isMovingForward = dirValue > 0.1f;
        bool isMovingBackward = dirValue < -0.1f;
        bool isInputForward = VerticalInput > 0.1f;
        bool isInputBackward = VerticalInput < -0.1f;
        bool isInputNone = Mathf.Abs(VerticalInput) < 0.1f;
        bool isStationary = speed < 0.5f;

        bool sameDirection = (isMovingForward && isInputForward) || (isMovingBackward && isInputBackward);

        foreach (var keyValue in WheelDataDict)
        {
            foreach (var wheelData in keyValue.Value)
            {
                if (IsBraking)
                {
                    // Manual braking overrides everything
                    wheelData.wheelCollider.brakeTorque = _VehicleInfoSO.breakForce;
                }
                //else if (!sameDirection && !isStationary)
                //{
                //    // If input is opposite or none, and we're moving  brake
                //    wheelData.wheelCollider.brakeTorque = VehicleInfoSO.breakForce;
                //}
                else
                {
                    // No brake, allow movement or start from idle
                    wheelData.wheelCollider.brakeTorque = 0f;
                }
            }
        }
    }
    void HandleDrift()
    {
        WheelFrictionCurve wheelFriction = _WheelData(WheelPos.Back)[0].wheelCollider.sidewaysFriction;

        if (IsBraking)
        {
            wheelFriction.stiffness = Mathf.Lerp(wheelFriction.stiffness, targetSideWaysFrictionStiffness, Time.deltaTime * targetSideWaysFrictionStiffnessTransitionValue);
        }
        else
        {
            wheelFriction.stiffness = Mathf.Lerp(wheelFriction.stiffness, defaultSideWaysFrictionStiffness, Time.deltaTime * defaulSideWaysFrictionStiffnessTransitionValue);
        }

        foreach (var wheel in _WheelData(WheelPos.Back))
        {
            wheel.wheelCollider.sidewaysFriction = wheelFriction;
        }
    }
    IEnumerator DetectSlip()
    {
        while (isActiveAndEnabled)
        {
            bool isSlipping = false;
            float slipValue = 0;
            int totalTires = 0;
            foreach (var keyValue in groundVehicle.WheelDataDict)
            {
                foreach (var wheel in keyValue.Value)
                {
                    totalTires++;
                    if (wheel.wheelCollider.GetGroundHit(out WheelHit wheelHit))
                    {
                        slipValue += wheelHit.sidewaysSlip;
                        if (Mathf.Abs(wheelHit.sidewaysSlip) > slipDetectOffset)
                        {
                            isSlipping = true;
                        }
                    }
                    wheel.tyreTrailRenderer.emitting = isSlipping;
                    if (isSlipping)
                    {
                        wheel.tyreTyreSmoke.Play();
                    }
                    else
                    {
                        wheel.tyreTyreSmoke.Stop();
                    }
                }
            }
            float averageSlipvalue = slipValue / totalTires;

            vehicleSoundHandler.SetTyreScreechAudioSource(isSlipping, averageSlipvalue);

            yield return new WaitForFixedUpdate();
        }
    }
    //IEnumerator ControlAngularVelocity()
    //{
    //    while (isActiveAndEnabled)
    //    {
    //        if (RB.angularVelocity.magnitude > 1)
    //        {
    //            RB.angularVelocity = Vector3.Lerp(RB.angularVelocity, Vector3.zero, Time.fixedDeltaTime * RB.angularVelocity.magnitude * maxAngularVelocityTransition);
    //        }
    //        yield return new WaitForFixedUpdate();
    //    }
    //}
    public override void OnEnable()
    {
        base.OnEnable();
    }
    public override void OnDisable()
    {
        base.OnDisable();
    }
    public override void UpdateReferences()
    {
        groundVehicle = GetComponent<GroundVehicle>();
        vehicleSoundHandler = GetComponent<VehicleSoundHandler>();

        VehicleModuleType = VehicleModuleType.DriftHandler;
        base.UpdateReferences();
    }
}
