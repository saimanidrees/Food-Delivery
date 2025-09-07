using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleManager : MonoBehaviour
{
    [TitleGroup("Refs"), SerializeField] List<VehicleBase> vehicleBaseList = null;
    [TitleGroup("Refs"), SerializeField] Transform defaultVehicleSpawnVehicleTrans = null;

    [TitleGroup("Debug"), SerializeField] VehicleBase currentVehicleBase = null;

    public int CurrentEquipedVehicle { get => SaveSystem.CurrentEquipedVehicle; set => SaveSystem.CurrentEquipedVehicle = value; }
    public bool GetVehicleUnlockStatus(int vehicleIndex) { return SaveSystem.GetVehicleUnlockStatus(vehicleIndex); }
    public void SetVehicleUnlockStatus(int vehicleIndex, bool status) { SaveSystem.SetVehicleUnlockStatus(vehicleIndex, status); }

    public static VehicleManager Instance = null;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public IEnumerator Initialize()
    {
        foreach (var vehicleBase in vehicleBaseList)
        {
            PoolSystemManager.Instance.RegisterObject(vehicleBase.gameObject, 1);
        }

        GameplayUIManager.Instance.UpdateVehicleSelection(vehicleBaseList);

        yield return null;
    }
    public void SpawnVehicle(int vehicleIndex)
    {
        Vector3 spawnPos = defaultVehicleSpawnVehicleTrans.transform.position;
        Quaternion spawnRot = defaultVehicleSpawnVehicleTrans.transform.rotation;

        if (currentVehicleBase)
        {
            spawnPos = currentVehicleBase.transform.position;
            spawnRot = currentVehicleBase.transform.rotation;
            PoolSystemManager.Instance.ReturnPooledObject(currentVehicleBase.GetComponent<ObjectToPool>());
        }
        CurrentEquipedVehicle = vehicleIndex;
        currentVehicleBase = PoolSystemManager.Instance.GetPooledObject(vehicleBaseList[CurrentEquipedVehicle].gameObject, spawnPos, spawnRot).GetComponent<VehicleBase>();
    }

}
