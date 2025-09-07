using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum VehicleModuleType
{
    GearBox,
    SoundHandler,
    DriftHandler,
    NOSHandler,
}

public class VehicleModuleBase : MonoBehaviour
{
    public bool isInitialize = false;

    [Header("<=====Debug/Testing========>")]
    [SerializeField] VehicleModuleType vehicleModuleType;

    public VehicleModuleType VehicleModuleType { get { return vehicleModuleType; } set { vehicleModuleType = value; } }

    //public VehicleComponentsType vehicleComponentType;
    public virtual void Awake()
    {

    }
    public virtual void UpdateReferences()
    {

    }
    public virtual IEnumerator Initialize()
    {
        isInitialize = true;
        yield return null;
    }
    public virtual void SetForDrive(bool value)
    {

    }
    public virtual void OnEnable()
    {

    }
    public virtual void OnDisable()
    {

    }
}
