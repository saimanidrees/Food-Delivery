using DG.Tweening;
using Gley.TrafficSystem.Internal;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Gley.TrafficSystem.Internal.Wheel;

public class VehicleGearBoxHandler : GroundVehicleModuleBase
{
    [Header("<=======Variable========>")]
    [SerializeField] AnimationCurve speedCurve;
    [SerializeField] float startIgnitionDelay = 1;

    [TitleGroup("Fuel"), SerializeField] bool useFuel = true;
    [TitleGroup("Fuel"), SerializeField] float totalFuelValue = 1000;

    [TitleGroup("Refs"), SerializeField] GroundVehicle groundVehicleBase = null;

    [TitleGroup("Debug"), SerializeField, ReadOnly] float currentMotorForce = 0;
    [SerializeField] bool isEngineOn = false;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float currentFuelValue = 0;


    float VerticalInput => groundVehicleBase.VerticalInput;
    float CurrentSpeed => groundVehicleBase.CurrentSpeed;
    public bool IsEngineOn => isEngineOn;
    VehicleInfoSO _VehicleInfoStats => groundVehicleBase.VehicleInfoSO;
    public int IdleMotorForce => _VehicleInfoStats.idleMotorForce;
    public int ForceAtTopSpeed => _VehicleInfoStats.forceAtTopSpeed;
    public int MaxSpeed => _VehicleInfoStats.maxSpeed;
    public float CurrentMotorForce => currentMotorForce;
    List<WheelData> _WheelData(WheelPos side) => groundVehicleBase.WheelDataDict[side];
    public bool HasFuel => currentFuelValue > 0;

    public override void Awake()
    {
        VehicleModuleType = VehicleModuleType.GearBox;
        base.Awake();
    }
    public override void UpdateReferences()
    {
        groundVehicleBase = GetComponent<GroundVehicle>();

        Keyframe[] keys = speedCurve.keys;

        if (keys.Length < 2)
        {
            keys = new Keyframe[2];
        }

        keys[0].time = 0;
        keys[0].value = IdleMotorForce;

        keys[1].time = MaxSpeed;
        keys[1].value = ForceAtTopSpeed;

        speedCurve.keys = keys; // IMPORTANT: Apply the modified keys back to the curve

        base.UpdateReferences();
    }
    public override IEnumerator Initialize()
    {
        currentFuelValue = totalFuelValue;
        isInitialize = true;
        yield return StartCoroutine(base.Initialize());
    }

    public override void SetForDrive(bool value)
    {
        if (isInitialize)
        {
            if (value)
            {
                StartCoroutine(StartEngineCoroutine());
            }
            else
            {
                isEngineOn = false;
            }
        }


        base.SetForDrive(value);
    }
    IEnumerator StartEngineCoroutine()
    {
        yield return new WaitForSeconds(startIgnitionDelay);

        if (isActiveAndEnabled)
        {
            isEngineOn = true;
        }
    }
    private void FixedUpdate()
    {
        if (!isEngineOn)
            return;

        currentMotorForce = speedCurve.Evaluate(CurrentSpeed);
        UpdateEnginePower(currentMotorForce);
    }
    public void UpdateEnginePower(float currentMotorForce)
    {
        if (useFuel)
        {
            UpdateFuel(currentMotorForce);
        }
        float motorForceToApply = (HasFuel && CurrentSpeed < MaxSpeed) ? (VerticalInput > 0 ? VerticalInput : VerticalInput * 0.5f) * (currentMotorForce) : 0;

        foreach (var wheelData in _WheelData(WheelPos.Back))
        {
            wheelData.wheelCollider.motorTorque = motorForceToApply;
        }

        float maxSpeed = VerticalInput > 0 ? MaxSpeed : MaxSpeed * 0.25f;

        if (CurrentSpeed > MaxSpeed)
        {
            groundVehicleBase.RB.velocity = Vector3.ClampMagnitude(groundVehicleBase.RB.velocity, maxSpeed);
        }
        Debug.Log("CurrentSpeed = " + CurrentSpeed);
        Debug.Log("MaxSpeed = " + maxSpeed);
    }
    void UpdateFuel(float currentMotorForce)
    {
        currentFuelValue -= VerticalInput != 0 ? (currentMotorForce / 1000) * Time.deltaTime : 0;

        if (currentFuelValue >= 0)
        {
            //GameplayUIManager.Instance.UpdateFuel(currentFuelValue / totalFuelValue);
        }
    }
    public void RefillFuel()
    {
        DOTween.To(() => currentFuelValue, x => currentFuelValue = x, totalFuelValue, 0.25f);
    }
    public override void OnEnable()
    {
        base.OnEnable();
    }

    public override void OnDisable()
    {
        base.OnDisable();
    }
}
