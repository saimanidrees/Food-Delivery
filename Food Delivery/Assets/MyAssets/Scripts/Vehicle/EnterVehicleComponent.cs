using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterVehicleComponent : MonoBehaviour
{
    [Header("<-------Debug/Testing------->")]
    public VehicleBase vehicleBase = null;
    private void Awake()
    {
        vehicleBase = GetComponentInParent<VehicleBase>();
        vehicleBase.EnterVehicleComponent = this;
    }
}
