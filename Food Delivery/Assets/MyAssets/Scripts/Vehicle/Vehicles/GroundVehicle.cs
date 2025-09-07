using Gley.TrafficSystem.Internal;
using Gley.TrafficSystem;
using MTAssets.EasyMinimapSystem;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
using System;
using Sirenix.OdinInspector;



[Serializable]
public enum WheelPos
{
    Front,
    Back,
    Other
}
[System.Serializable]
public class WheelData
{
    public Transform wheelTransform;
    public Transform wheelGraphics;
    public WheelPos wheelPosition;
    public WheelCollider wheelCollider;
    public TrailRenderer tyreTrailRenderer;
    public ParticleSystem tyreTyreSmoke;
    public float wheelRadius;
    public float wheelCircumference;
    public float maxSuspension;
    public float raycastLength;
}
[System.Serializable]
public class WheelFriction
{
    [TitleGroup("Stifness"), SerializeField] public float stiffness = 2;
}

[System.Serializable]
public class WheelSetting
{
    [TitleGroup("WheelSetting"), SerializeField] public float wheelDampingRate = 0.25f;
    [TitleGroup("WheelSetting"), SerializeField] public float suspensionDistance = 0.15f;

    [TitleGroup("SuspensionSpring"), SerializeField] public float spring = 22500;
    [TitleGroup("SuspensionSpring"), SerializeField] public float damper = 2250;
    [TitleGroup("SuspensionSpring"), SerializeField] public float targetPosition = 0.38f;

    [TitleGroup("ForwardFriction"), SerializeField] public WheelFriction forwardWheelFriction;
    [TitleGroup("SidewayFriction"), SerializeField] public WheelFriction sidewayWheelFriction;

    public void SetWheel(WheelCollider wheelCollider)
    {
        wheelCollider.wheelDampingRate = wheelDampingRate;
        wheelCollider.suspensionDistance = suspensionDistance;

        JointSpring jointSpring = wheelCollider.suspensionSpring;
        jointSpring.spring = spring;
        jointSpring.damper = damper;
        jointSpring.targetPosition = targetPosition;
        wheelCollider.suspensionSpring = jointSpring;


        WheelFrictionCurve wheelCurve = wheelCollider.forwardFriction;
        wheelCurve.stiffness = forwardWheelFriction.stiffness;
        wheelCollider.forwardFriction = wheelCurve;

        wheelCurve = wheelCollider.sidewaysFriction;
        wheelCurve.stiffness = sidewayWheelFriction.stiffness;
        wheelCollider.sidewaysFriction = wheelCurve;
    }
}

public class GroundVehicle : VehicleBase
{
    [TitleGroup("Config"), SerializeField] GameObject exhaustParticleParentObj = null;
    [TitleGroup("Config"), SerializeField] float maxSuspension = 1;


    [TitleGroup("FrontWheelSettings"), SerializeField] WheelSetting frontWheelSetting;
    [TitleGroup("BackWheelSettings"), SerializeField] WheelSetting backWheelSetting;

    #region <========Debug/Testing========>
    [TitleGroup("Debug"), SerializeField, ReadOnly] bool isBraking = false;
    [TitleGroup("Debug"), SerializeField, ReadOnly] List<WheelData> wheelDataList;
    [TitleGroup("Debug"), ShowInInspector, ReadOnly] Dictionary<WheelPos, List<WheelData>> wheelDataDict = new();

    //[SerializeField] EnterVehicleComponent enterVehicleComponent = null;
    #endregion

    #region <========Properties========>
    //public VehicleSpawnedType _VehicleSpawnedType
    //{
    //    get { return VehicleSpawnedType; }
    //    set { VehicleSpawnedType = value; }
    //}
    List<WheelData> _WheelDataList(WheelPos side) => wheelDataDict[side];
    public Dictionary<WheelPos, List<WheelData>> WheelDataDict => wheelDataDict;
    public bool IsBraking { get => isBraking; set => isBraking = value; }

    #endregion

    #region <========Initialization========>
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
        foreach (var wheelData in wheelDataList)
        {
            WheelPos wheelpos = wheelData.wheelPosition;

            if (!wheelDataDict.ContainsKey(wheelData.wheelPosition))
            {
                wheelDataDict.Add(wheelpos, new());
            }
            wheelDataDict[wheelpos].Add(wheelData);
        }

        //if (_VehicleSpawnedType != VehicleSpawnedType.Traffic)
        //{
        //    StartCoroutine(RemoveVehicleFromTrafficSystem());
        //}

        exhaustParticleParentObj.SetActive(false);
        //VehicleCornersTransList = vehicleComponent.vehicleCornersTransList;

        yield return StartCoroutine(base.Initialize());
    }
    public override void OnCollisionStay(Collision collision)
    {
        base.OnCollisionStay(collision);
    }

    IEnumerator RemoveVehicleFromTrafficSystem()
    {
        yield return new WaitUntil(() => API.IsInitialized());
        PlayerTakingThisVehicle();
    }
    #endregion

    #region <========Runtime / FixedUpdate========>
    public override void UpdateBehaviour()
    {
        UpdateUIElements();
        UpdateBrakeLights();

        base.UpdateBehaviour();
    }
    #endregion
    #region <========Input Handling========>

    #endregion

    #region <========Vehicle Logic========>
    public override void HandleSteering()
    {
        foreach (var keyValue in wheelDataDict)
        {
            if (keyValue.Key == WheelPos.Front)
            {
                foreach (var wheelData in keyValue.Value)
                {
                    // Smooth steering
                    wheelData.wheelCollider.steerAngle = Mathf.Lerp(wheelData.wheelCollider.steerAngle, CurrentSteerAngle, SmoothSteerRate * Time.deltaTime);
                }
            }
        }
        base.HandleSteering();
    }

    //protected virtual void HandleSteering()
    //{
    //    currentSteerAngle = VehicleInfoSO.steerAngle * HorizontalInput;

    //    foreach (var keyValue in wheelDataDict)
    //    {
    //        if (keyValue.Key == WheelPos.Front)
    //        {
    //            foreach (var wheelData in keyValue.Value)
    //            {
    //                wheelData.wheelCollider.steerAngle = Mathf.Lerp(wheelData.wheelCollider.steerAngle, currentSteerAngle, SmoothSteerRate * Time.deltaTime);
    //            }
    //        }
    //    }
    //}

    IEnumerator UpdateWheelsCoroutine()
    {
        while (isActiveAndEnabled)
        {
            foreach (var keyValue in wheelDataDict)
            {
                foreach (var wheelData in keyValue.Value)
                {
                    UpdateSingleWheel(wheelData);
                }
            }
            yield return new WaitForFixedUpdate();
        }
    }

    public virtual void UpdateSingleWheel(WheelData wheelData)
    {
        WheelCollider wheelCollider = wheelData.wheelCollider;
        Transform wheelTransform = wheelData.wheelGraphics;

        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.rotation = rot;
        wheelTransform.position = pos;
    }

    void UpdateUIElements()
    {
        //GameplayUIManager.Instance.UpdateSpeedTxt(CurrentSpeed);
    }

    void UpdateBrakeLights()
    {
        if (BrakeLightObj.activeInHierarchy != IsBraking)
        {
            BrakeLightObj.SetActive(IsBraking);
        }
    }
    #endregion

    #region <========Vehicle Control Ownership========>
    public override void PlayerTakingThisVehicle()
    {
        TakeVehicleFromTrafficSystem();
        base.PlayerTakingThisVehicle();
    }
    public void TakeVehicleFromTrafficSystem()
    {
        int vehicleIndex = API.GetVehicleIndex(gameObject);

        if (vehicleIndex != -1)
        {
            //API.ExcludeVehicleFromSystem(vehicleIndex);
            API.RemoveVehicleControl(vehicleIndex);

            SetWheelColliders(true);
        }
        //vehicleComponent.GetBodyCollider().gameObject.layer = LayerMask.NameToLayer("Player");
        //vehicleComponent.IsUsedByTrafficSystem = false;
        //vehicleComponent.frontTrigger.gameObject.SetActive(false);
    }
    public override void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingSittingVehicleComplete, bool skipTransition = false)
    {
        base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingSittingVehicleComplete, skipTransition);
    }
    public override void ExitingVehicle(Transform playerTrans, Action startExiting, Action onExitVehicle)
    {
        base.ExitingVehicle(playerTrans, startExiting, onExitVehicle);
    }
    public override void TakeVehicleControls(MyCharacterController _myCharacterController, CharacterRigHandler characterRigHandler)
    {
        base.TakeVehicleControls(_myCharacterController, characterRigHandler);
        //GameplayUIManager.Instance.SetGroundVehicleControls(true);
    }

    public override void ReleaseVehicleControls()
    {
        base.ReleaseVehicleControls();
    }
    public override void SubscribeControls()
    {
        base.SubscribeControls();
    }

    public override void UnsubscribeConstrols()
    {
        base.UnsubscribeConstrols();
    }

    public void SetWheelColliders(bool state)
    {
        foreach (var keyValue in wheelDataDict)
        {
            foreach (var wheelData in keyValue.Value)
            {
                wheelData.wheelCollider.enabled = state;
            }
        }
    }
    #endregion

    #region <========Ignition Handling========>
    public override IEnumerator StartIgnition()
    {
        StartCoroutine(UpdateWheelsCoroutine());
        exhaustParticleParentObj.SetActive(true);
        yield return StartCoroutine(base.StartIgnition());
    }

    public override IEnumerator StopIgnition()
    {
        exhaustParticleParentObj.SetActive(false);
        yield return StartCoroutine(base.StopIgnition());
    }
    public override void SetForFirstPerson()
    {
        base.SetForFirstPerson();
    }
    public override void SetForThirdPerson()
    {
        base.SetForThirdPerson();
    }

    #endregion

    private void OnDrawGizmos()
    {
        if (!IsInitialize) return;

        Gizmos.color = Color.yellow;
        foreach (var cornerTrans in VehicleCornersTransList)
        {
            Gizmos.DrawWireSphere(cornerTrans.position, 0.1f);
        }
    }
    public override void AddRequiredComponentsAndSetReferences()
    {
        AssignWheels();
        SetPivotOnBackWheels();
        SetWheelDimensions();
        SetWheelColliders();
        //SetCornersForPath();
        SetTyreTrails();
        base.AddRequiredComponentsAndSetReferences();
    }
    private void AssignWheels()
    {
        string carHolderName = "CarHolder";
        Transform carHolderTrans = transform.Find(carHolderName);
        if (carHolderTrans == null)
        {
            Debug.LogError("CarHolder Not Found");
            return;
        }

        string wheelHolderName = "Wheels";
        Transform wheelHolderTrans = carHolderTrans.Find(wheelHolderName) ?? new GameObject(wheelHolderName).transform;

        if (wheelHolderTrans == null)
        {
            Debug.LogError("Wheels Not Found");
            return;
        }

        //verify if wheels ware already assigned
        bool allAssigned = true;
        if (wheelDataList != null)
        {
            if (wheelDataList.Count < 2)
            {
                allAssigned = false;
            }
            for (int i = 0; i < wheelDataList.Count; i++)
            {
                if (wheelDataList[i].wheelTransform == null)
                {
                    allAssigned = false;
                }
            }
        }
        else
        {
            allAssigned = false;
        }

        if (allAssigned == true)
        {
            Debug.Log("All wheels ware manually assigned, make sure they are correct");
            return;
        }

        if (wheelHolderTrans.childCount == 0)
        {
            //LogError(ref correct, "No GameObject was not found under " + _wheelsHolderName);
        }

        wheelDataList = new();
        for (int i = 0; i < wheelHolderTrans.childCount; i++)
        {
            wheelDataList.Add(new());

            wheelDataList[i].wheelTransform = wheelHolderTrans.GetChild(i);
            if (wheelDataList[i].wheelTransform.name.Contains("Front"))
            {
                wheelDataList[i].wheelPosition = WheelPos.Front;
            }
            if (wheelDataList[i].wheelTransform.name.Contains("Back") || wheelDataList[i].wheelTransform.name.Contains("Rear"))
            {
                wheelDataList[i].wheelPosition = WheelPos.Back;
            }
            try
            {
                wheelDataList[i].wheelGraphics = wheelHolderTrans.GetChild(i).GetChild(0);
            }
            catch
            {
                //LogError(ref correct, "No GameObject was not found under " + wheelHolderTrans.GetChild(i).name);
            }
        }
    }
    private void SetPivotOnBackWheels()
    {
        Vector3 poz = new Vector3();
        int nr = 0;
        for (int i = 0; i < wheelDataList.Count; i++)
        {
            if (wheelDataList[i].wheelPosition == WheelPos.Back)
            {
                nr++;
                poz += wheelDataList[i].wheelTransform.localPosition;
            }
        }
        string carHolderName = "CarHolder";
        Transform carHolderTrans = transform.Find(carHolderName) ?? new GameObject(carHolderName).transform;
        carHolderTrans.localPosition = new Vector3(0, 0, -(poz / nr).z);
    }
    private void SetWheelDimensions()
    {
        for (int i = 0; i < wheelDataList.Count; i++)
        {
            MeshFilter[] allMeshes = wheelDataList[i].wheelTransform.GetComponentsInChildren<MeshFilter>();
            if (allMeshes.Length == 0)
            {
                //Debug.LogWarning("No meshes found inside " + targetScript.allWheels[0].wheelTransform);
            }

            float maxSize = 0;
            float wheelRadius = 0;
            //create mesh
            for (int j = 0; j < allMeshes.Length; j++)
            {
                float xSize = allMeshes[j].sharedMesh.bounds.size.x * allMeshes[j].transform.lossyScale.x;
                float ySize = allMeshes[j].sharedMesh.bounds.size.y * allMeshes[j].transform.lossyScale.y;
                float zSize = allMeshes[j].sharedMesh.bounds.size.z * allMeshes[j].transform.lossyScale.z;
                bool changed = false;
                if (xSize > maxSize)
                {
                    maxSize = xSize;
                    changed = true;
                }
                if (ySize > maxSize)
                {
                    maxSize = ySize;
                    changed = true;
                }
                if (zSize > maxSize)
                {
                    maxSize = zSize;
                    changed = true;
                }
                if (changed)
                {
                    wheelRadius = Mathf.Max(xSize, ySize, zSize);
                    wheelRadius /= 2;
                }
            }
            if (wheelDataList[i].wheelRadius == 0)
            {
                wheelDataList[i].wheelRadius = wheelRadius;
            }
            if (maxSuspension == 0)
            {
                wheelDataList[i].maxSuspension = wheelRadius / 2;
            }
            else
            {
                wheelDataList[i].maxSuspension = maxSuspension;
            }

            wheelDataList[i].raycastLength = wheelDataList[i].wheelRadius + wheelDataList[i].maxSuspension;
            wheelDataList[i].wheelCircumference = wheelDataList[i].wheelRadius * Mathf.PI * 2;
        }
    }
    public void SetWheelColliders()
    {
        string carHolderName = "CarHolder";
        Transform carHolderTrans = transform.Find(carHolderName);

        if (carHolderTrans.transform.Find("WheelColliders"))
        {
            DestroyImmediate(carHolderTrans.transform.Find("WheelColliders").gameObject);
        }

        GameObject wheelColliderParentObj = new("WheelColliders");
        wheelColliderParentObj.transform.SetParent(carHolderTrans);
        wheelColliderParentObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        for (int i = 0; i < wheelDataList.Count; i++)
        {
            WheelData wheel = wheelDataList[i];

            GameObject wheelColliderGO = new("WheelCollider_" + i);
            wheelColliderGO.transform.SetParent(wheelColliderParentObj.transform);
            wheelColliderGO.transform.SetPositionAndRotation(wheel.wheelGraphics.position, wheel.wheelGraphics.rotation);
            wheel.wheelCollider = wheelColliderGO.AddComponent<WheelCollider>();
            wheel.wheelCollider.radius = wheel.wheelRadius;
            wheel.wheelCollider.suspensionDistance = wheel.maxSuspension;

            if (wheel.wheelPosition == WheelPos.Front)
            {
                frontWheelSetting.SetWheel(wheel.wheelCollider);
            }
            else
            {
                backWheelSetting.SetWheel(wheel.wheelCollider);
            }
        }
    }
    public void SetTyreTrails()
    {
        string carHolderName = "CarHolder";
        Transform carHolderTrans = transform.Find(carHolderName);
        Transform tyreTrailsParentTrans = carHolderTrans.Find("TyreTrails");

        if (tyreTrailsParentTrans == null)
        {
            Debug.LogError("TyreTrails Object Not Present In " + carHolderTrans);
            return;
        }

        int i = 0;
        foreach (var wheel in wheelDataList)
        {
            GameObject trailObj = tyreTrailsParentTrans.GetChild(i).gameObject;
            trailObj.transform.localPosition = wheel.wheelTransform.localPosition;
            wheel.tyreTrailRenderer = trailObj.GetComponent<TrailRenderer>();
            wheel.tyreTyreSmoke = trailObj.transform.GetChild(0).GetComponent<ParticleSystem>();
            i++;
        }
    }
}
