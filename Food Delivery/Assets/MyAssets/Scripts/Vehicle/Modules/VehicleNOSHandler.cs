using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class VehicleNOSHandler : GroundVehicleModuleBase
{
    [Header("<=========Refernces========>")]
    [SerializeField] GameObject nosParticlesObj = null;

    [Header("<=======Variable========>")]
    [SerializeField] float nosForce = 50;
    [SerializeField] float maxNOSFuel = 1;
    [SerializeField] float nosBurnRate = 0.2f;
    [SerializeField] float fuelRefillRate = 0.1f;

    [Header("<=========Debug/Testing========>")]
    public Rigidbody rb = null;
    public VehicleBase vehicleBase = null;
    [SerializeField] float currentNosValue = 0;
    [SerializeField] VehicleSoundHandler vehicleSoundHandler = null;
    bool isNOSOn = false;
    bool IsNosAvailable => currentNosValue > 0;
    float CurrentSpeed => vehicleBase.CurrentSpeed;

    VehicleSoundHandler VehicleSoundHandler
    {
        get
        {
            return vehicleSoundHandler;
        }
    }
    
    public override void Awake()
    {
        base.Awake();
    }
    public override void UpdateReferences()
    {
        vehicleSoundHandler = GetComponent<VehicleSoundHandler>();
        vehicleBase = GetComponent<VehicleBase>();
        VehicleModuleType = VehicleModuleType.NOSHandler;
        currentNosValue = 0;
        base.UpdateReferences();
    }
    public override IEnumerator Initialize()
    {
        currentNosValue = maxNOSFuel;
        yield return StartCoroutine(base.Initialize());
    }
    public override void SetForDrive(bool value)
    {
        if (!isInitialize) return;

        if (value)
        {
            ControlsInputManager.Instance.onNos += OnNOS;
            StartCoroutine(UpdateNOS());
        }
        else
        {
            ControlsInputManager.Instance.onNos -= OnNOS;
        }
        //GameplayUIManager.Instance.SetNOSBtn(value);

        base.SetForDrive(value);
    }
    IEnumerator UpdateNOS()
    {
        while (isActiveAndEnabled)
        {
            currentNosValue -= (isNOSOn ? nosBurnRate : -(fuelRefillRate * (CurrentSpeed + 0.001f))) * Time.deltaTime;
            currentNosValue = Mathf.Clamp(currentNosValue, -0.1f, maxNOSFuel);
            //GameplayUIManager.Instance.UpdateNOSFill(currentNosValue);
            bool turnNOSOn = isNOSOn && IsNosAvailable;

            if (turnNOSOn)
            {
                //carControllerPrefab.VerticalInput = 1;
                rb.AddForce(rb.velocity.normalized * nosForce, ForceMode.Acceleration);
            }

            if (nosParticlesObj.activeInHierarchy != turnNOSOn)
            {
                nosParticlesObj.SetActive(turnNOSOn);
                VehicleSoundHandler.SetNOS(turnNOSOn);
            }

            yield return new WaitForFixedUpdate();
        }
    }
    public void OnNOS(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            isNOSOn = true;
        }
        else if (ctx.canceled)
        {
            isNOSOn = false;
        }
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
