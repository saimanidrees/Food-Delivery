using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundVehicleModuleBase : VehicleModuleBase
{
    public override void Awake()
    {
        base.Awake();
    }

    public override void UpdateReferences()
    {
        base.UpdateReferences();
    }
    public override IEnumerator Initialize()
    {
        yield return StartCoroutine(base.Initialize());
    }
    public override void SetForDrive(bool value)
    {
        base.SetForDrive(value);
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
