using DG.Tweening;
using Gley.TrafficSystem;
using Gley.TrafficSystem.Internal;
using MTAssets.EasyMinimapSystem;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum VehicleType
{
    None,
    Bike,
    Car,
    Scooty,
    Hoverboard,
    Helicopter
}

public class VehicleBase : MonoBehaviour, IDamagableInterface
{
    #region <========Vehicle Configuration========>
    [TitleGroup("Config"), SerializeField] VehicleInfoSO vehicleInfoSO;
    [TitleGroup("Config"), SerializeField] VehicleSeatInfoBase vehicleInfoSeatBase = null;

    [TitleGroup("Config"), SerializeField] GameObject brakeLightObj = null;
    [TitleGroup("Config"), SerializeField] Transform thirdPersonCameraPosTrans = null;
    [TitleGroup("Config"), SerializeField] Transform firstPersonCameraPosTrans = null;
    [TitleGroup("Config"), SerializeField] Transform handleTrans = null;
    [TitleGroup("Config"), SerializeField] Transform handPivotTrans = null;

    [TitleGroup("Shadow"), SerializeField] Transform shadowHolder = null;
    [TitleGroup("Shadow"), SerializeField] float shadowShowDistance = 10;

    [TitleGroup("GroundRaycast"), SerializeField] LayerMask groundLayerToDetect;

    [TitleGroup("Steer"), SerializeField] float smoothSteerRate = 10;
    [TitleGroup("Config"), SerializeField] float turnSmoothValue = 10;

    [TitleGroup("FirstPersonSettings"), SerializeField] private GameObject playerHandObj;

    [TitleGroup("Corners"), SerializeField] Vector3 vehicleCornerOffset = Vector3.one;
    [TitleGroup("Corners"), SerializeField] Vector3 vehicleGateOffset = Vector3.zero;

    [TitleGroup("Debug"), SerializeField, ReadOnly] VehicleType vehicleType;
    [TitleGroup("Debug"), SerializeField, ReadOnly] Collider bodyCollider;
    [TitleGroup("Debug"), SerializeField, ReadOnly] List<Transform> vehicleCornerTransList = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] EnterVehicleComponent enterVehicleComponent = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] MinimapCamera minimapCamera = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] MinimapItem minimapItem = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] Rigidbody rb;
    [TitleGroup("Debug"), SerializeField, ReadOnly] Transform cOM = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] VehicleModuleBase[] vehicleModuleBaseArr = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] bool isInitialize = false;
    [TitleGroup("Debug"), ShowInInspector, ReadOnly] Dictionary<VehicleModuleType, VehicleModuleBase> vehicleModuleTypeDict = new();
    [TitleGroup("Debug"), SerializeField, ReadOnly] bool isControlledByPlayer = false;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float triggerCoolDown = 0;
    [TitleGroup("Debug"), SerializeField, ReadOnly] Vector2 moveInput = Vector2.zero;
    [TitleGroup("Debug"), SerializeField, ReadOnly] bool isGrounded = false;
    [TitleGroup("Debug"), SerializeField, ReadOnly] bool isFirstPerson = false;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float groundYPos = 0;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float distanceFromGround = 0;
    [TitleGroup("Debug"), SerializeField, ReadOnly] MyCharacterController myCharacterController = null;
    [TitleGroup("Debug"), SerializeField, ReadOnly] float currentSteerAngle;
    #endregion

    #region Properties

    public Rigidbody RB => rb;
    public VehicleInfoSO VehicleInfoSO => vehicleInfoSO;
    public VehicleType VehicleType { get => vehicleType; set => vehicleType = value; }
    public VehicleSeatInfoBase VehicleSeatInfoBase => vehicleInfoSeatBase;
    public MinimapCamera MinimapCamera => minimapCamera;
    public MinimapItem MinimapItem => minimapItem;
    public GameObject BrakeLightObj { get { return brakeLightObj; } set { brakeLightObj = value; } }
    public Transform ThirdPersonCameraPosTrans { get { return thirdPersonCameraPosTrans; } set { thirdPersonCameraPosTrans = value; } }
    public Transform FirstPersonCameraPosTrans { get { return firstPersonCameraPosTrans; } set { firstPersonCameraPosTrans = value; } }
    public Transform _COM { get { return cOM; } set { cOM = value; } }
    public bool IsControlledByPlayer => isControlledByPlayer;
    public VehicleModuleBase GetVehicleModuleBase(VehicleModuleType type) => vehicleModuleTypeDict[type];
    public List<Transform> VehicleCornersTransList { get { return vehicleCornerTransList; } set { vehicleCornerTransList = value; } }
    public bool IsInitialize => isInitialize;
    public float CurrentSpeed => RB.velocity.magnitude * 3.6f;
    public float SmoothSteerRate => smoothSteerRate;
    public EnterVehicleComponent EnterVehicleComponent { get { return enterVehicleComponent; } set { enterVehicleComponent = value; } }
    public float VerticalInput => moveInput.y;
    public float HorizontalInput => moveInput.x;
    public Collider BodyCollider { get { return bodyCollider; } set { bodyCollider = value; } }
    public int MaxSpeed => vehicleInfoSO.maxSpeed;

    public bool IsGrounded { get { return isGrounded; } }
    public float GroundYPos { get { return groundYPos; } }
    public float DistanceFromGround { get { return distanceFromGround; } }

    public Transform HandleTrans => handleTrans;
    public Transform HandPivotTrans => handPivotTrans;
    public float MinSteerAngle => vehicleInfoSO.minSteerAngle;
    public float CurrentSteerAngle => currentSteerAngle;

    #endregion Properties

    public virtual void Awake()
    {
        isInitialize = false;
        RB.isKinematic = true;
    }
    public virtual void Start()
    {
        StartCoroutine(Initialize());
    }
    public virtual IEnumerator Initialize()
    {

        foreach (var moduleBase in vehicleModuleBaseArr)
        {
            if (!vehicleModuleTypeDict.ContainsKey(moduleBase.VehicleModuleType))
            {
                vehicleModuleTypeDict.Add(moduleBase.VehicleModuleType, moduleBase);
            }
        }

        foreach (var keyValuePair in vehicleModuleTypeDict)
        {
            yield return StartCoroutine(keyValuePair.Value.Initialize());
        }
        RB.isKinematic = false;

        isInitialize = true;
        yield return null;
    }
    private void FixedUpdate()
    {
        if (!isControlledByPlayer)
            return;
        UpdateBehaviour();
        HandleSteering();
    }
    public virtual void UpdateBehaviour()
    {
        triggerCoolDown -= Time.deltaTime;
        if (triggerCoolDown < -0.1f)
        {
            triggerCoolDown = -0.1f;
        }
    }
    public virtual void HandleSteering()
    {
        // Clamp speed factor between 0–1
        float speedFactor = Mathf.Clamp01(CurrentSpeed / MaxSpeed);

        // Reduce steering angle at higher speed
        float adjustedSteerAngle = Mathf.Lerp(VehicleInfoSO.steerAngle, MinSteerAngle, speedFactor);

        // Apply input to steering
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, adjustedSteerAngle * HorizontalInput, Time.deltaTime * turnSmoothValue);
    }
    #region <========Vehicle Control Ownership========>
    public virtual void PlayerTakingThisVehicle()
    {

    }
    public virtual void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingSittingVehicleComplete, bool skipTransition = false)
    {
        onSittingSittingVehicleComplete?.Invoke();
        MyCustomLogs.Write("EnteredInVehicle");
    }
    public virtual void ExitingVehicle(Transform playerTrans, Action startExiting, Action onExitVehicle)
    {
        onExitVehicle?.Invoke();
        MyCustomLogs.Write("ExitedVehicles");
    }
    public virtual void TakeVehicleControls(MyCharacterController _myCharacterController, CharacterRigHandler characterRigHandler)
    {
        Debug.Log("TakeVehicleControls()");
        isControlledByPlayer = true;
        myCharacterController = _myCharacterController;
        vehicleInfoSeatBase.AssignSeatAndSetIK(myCharacterController.transform, characterRigHandler);
        SubscribeControls();
        MinimapCamera.enabled = true;
        MinimapItem.enabled = true;
        MiniMapHandler.Instance.SetMiniMap(true, MinimapCamera);
        MiniMapHandler.Instance.AddHighlightItem(MinimapItem);
        StartCoroutine(StartIgnition());
        StartCoroutine(DetectGroundCoroutine());
        GameplayUIManager.Instance.SetVehicleControls(true);
        SetForFirstPerson();
    }
    public virtual void ReleaseVehicleControls()
    {
        SetForThirdPerson();
        vehicleInfoSeatBase.ReleaseSeatAndSetIK();
        UnsubscribeConstrols();
        MiniMapHandler.Instance.SetMiniMap(false, null);
        MiniMapHandler.Instance.RemoveHighItem(MinimapItem);
        MinimapCamera.enabled = false;
        MinimapItem.enabled = false;
        if (gameObject.activeInHierarchy)
            StartCoroutine(StopIgnition());
        myCharacterController = null;
        isControlledByPlayer = false;
        GameplayUIManager.Instance.SetVehicleControls(false);
    }
    public virtual void SetForFirstPerson()
    {
        myCharacterController.SetPlayerMesh(false);
        if (playerHandObj) playerHandObj.SetActive(true);

        isFirstPerson = true;
    }
    public virtual void SetForThirdPerson()
    {
        myCharacterController.SetPlayerMesh(true);
        if (playerHandObj) playerHandObj.SetActive(false);

        isFirstPerson = false;
    }
    public virtual void SubscribeControls()
    {
        ControlsInputManager.Instance.onMoveEvent += OnMoveEvent;
        ControlsInputManager.Instance.onCameraSwitch += OnCameraSwitch;
    }
    void OnCameraSwitch(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isFirstPerson = !isFirstPerson;
        }

        if (isFirstPerson)
        {
            SetForFirstPerson();
        }
        else
        {
            SetForThirdPerson();
        }
    }
    private void OnMoveEvent(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public virtual void UnsubscribeConstrols()
    {
        ControlsInputManager.Instance.onMoveEvent -= OnMoveEvent;
        ControlsInputManager.Instance.onCameraSwitch -= OnCameraSwitch;
    }
    #endregion

    #region <========Ignition Handling========>
    public virtual IEnumerator StartIgnition()
    {
        Debug.Log("StartIgnition");

        //GameplayUIManager.Instance.SetFuelPanel(useFuel);
        foreach (var keyValuePair in vehicleModuleTypeDict)
        {
            keyValuePair.Value.enabled = true;
            keyValuePair.Value.SetForDrive(true);
        }
        RB.centerOfMass = _COM.localPosition;
        yield return null;
    }

    public virtual IEnumerator StopIgnition()
    {
        Debug.Log("StopIgnition()");
        //GameplayUIManager.Instance.SetFuelPanel(false);
        foreach (var keyValuePair in vehicleModuleTypeDict)
        {
            keyValuePair.Value.enabled = false;
            keyValuePair.Value.SetForDrive(false);
        }
        yield return null;
    }
    IEnumerator DetectGroundCoroutine()
    {
        while (IsControlledByPlayer)
        {
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, math.INFINITY, groundLayerToDetect))
            {
                distanceFromGround = hitInfo.distance;
                isGrounded = distanceFromGround < 0.2f;
                if (hitInfo.distance <= shadowShowDistance)
                {
                    shadowHolder.position = new(shadowHolder.position.x, hitInfo.point.y, shadowHolder.position.z);
                    shadowHolder.localScale = Vector3.one * ((shadowShowDistance - hitInfo.distance) / shadowShowDistance);
                    groundYPos = hitInfo.point.y;
                }
                else
                {
                    shadowHolder.transform.localScale = Vector3.zero;
                }
            }
            shadowHolder.rotation = Quaternion.LookRotation(transform.forward, Vector3.up);
            yield return new WaitForSeconds(0.001f);
        }
    }
    #endregion <========Ignition Handling========>

    #region <========Fuel Handling========>

    public virtual void OnCollisionStay(Collision collision)
    {
        if (triggerCoolDown > 0)
            return;
        triggerCoolDown = 0.25f;

        if (collision.collider.TryGetComponent(out IDamagableInterface iDamagable))
        {
            float speed = RB.velocity.magnitude;
            if (speed > 2)
            {
                float impactEnergy = 0.5f * RB.mass * speed * 0.1f;
                iDamagable.TakeDamage(impactEnergy, collision.collider.ClosestPoint(transform.position), NatureElementType.Solid, 2);
            }
        }
    }

    #endregion
    void IDamagableInterface.TakeDamage(float damageValue, Vector3 hitPoint, NatureElementType hitElement, float stunDuration)
    {
        MyCustomLogs.Write("Vehicle Taking Damage");
    }
    #region EditorScripts

    [Button]
    public virtual void AddRequiredComponentsAndSetReferences()
    {
        string carHolderName = "CarHolder";
        Transform carHolderTrans = transform.Find(carHolderName);
        if (carHolderTrans == null)
        {
            Debug.LogError("CarHolder Not Found");
            return;
        }

        if (bodyCollider == null)
        {
            bodyCollider = carHolderTrans.GetComponentInChildren<BoxCollider>();
            if (bodyCollider == null)
            {
                GameObject obj = new GameObject("Colliders");
                obj.transform.SetParent(carHolderTrans);
                GameObject bodyColObj = new GameObject("BodyCollider");
                bodyColObj.transform.SetParent(obj.transform, false);
                obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                bodyColObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                bodyCollider = bodyColObj.AddComponent<BoxCollider>();
            }
        }

        SetCornersForPath();

        cOM = transform.Find("COM");
        if (cOM == null)
        {
            cOM = new GameObject("COM").transform;
            cOM.SetParent(transform);
            cOM.localPosition = Vector3.zero;
            cOM.localPosition = Vector3.down * (bodyCollider.bounds.size.y / 2);
        }
        if (!TryGetComponent(out rb))
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        if (!TryGetComponent(out minimapItem))
        {
            minimapItem = gameObject.AddComponent<MinimapItem>();
        }
        if (!TryGetComponent(out minimapCamera))
        {
            minimapCamera = gameObject.AddComponent<MinimapCamera>();
        }
        if (!TryGetComponent(out VehicleSoundHandler vehicleSoundHandler))
        {
            gameObject.AddComponent<VehicleSoundHandler>();
        }
        if (gameObject.GetComponent<VehicleGearBoxHandler>() == null)
        {
            gameObject.AddComponent<VehicleGearBoxHandler>();
        }
        if (enterVehicleComponent == null)
        {
            if (!bodyCollider.TryGetComponent(out enterVehicleComponent))
            {
                enterVehicleComponent = bodyCollider.AddComponent<EnterVehicleComponent>();
            }
        }
        vehicleModuleBaseArr = GetComponents<VehicleModuleBase>();

        foreach (var moduleBase in vehicleModuleBaseArr)
        {
            moduleBase.UpdateReferences();
            moduleBase.enabled = false;
        }
        MinimapCamera.enabled = false;
        MinimapItem.enabled = false;
        RB.isKinematic = false;
    }
    public void SetCornersForPath()
    {
        string carHolderName = "CarHolder";
        Transform carHolderTrans = transform.Find(carHolderName);

        if (carHolderTrans.transform.Find("CornersForPath"))
        {
            DestroyImmediate(carHolderTrans.transform.Find("CornersForPath").gameObject);
        }
        VehicleCornersTransList.Clear();
        GameObject wheelColliderParentObj = new("CornersForPath");
        wheelColliderParentObj.transform.parent = carHolderTrans;
        wheelColliderParentObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        Collider col = BodyCollider;
        Bounds bounds = col.bounds;
        Vector3 size = bounds.extents;

        // Define local-space offsets
        Vector3[] localOffsets = new Vector3[5];

        // Corners in local space
        localOffsets[0] = new Vector3(-size.x - vehicleCornerOffset.x, -size.y, -size.z - vehicleCornerOffset.z);
        localOffsets[1] = new Vector3(size.x + vehicleCornerOffset.x, -size.y, -size.z - vehicleCornerOffset.z);
        localOffsets[2] = new Vector3(size.x + vehicleCornerOffset.x, -size.y, size.z + vehicleCornerOffset.z);
        localOffsets[3] = new Vector3(-size.x - vehicleCornerOffset.x, -size.y, size.z + vehicleCornerOffset.z);
        localOffsets[4] = new Vector3(-size.x - vehicleGateOffset.x, -size.y, vehicleGateOffset.z);

        Vector3[] worldPositions = new Vector3[5];
        for (int i = 0; i < localOffsets.Length; i++)
        {
            worldPositions[i] = col.transform.TransformPoint(localOffsets[i]);
            worldPositions[i].y = transform.position.y;
        }
        foreach (var offset in worldPositions)
        {
            GameObject cornerObj = new();
            cornerObj.transform.SetPositionAndRotation(offset, Quaternion.identity);
            cornerObj.transform.parent = wheelColliderParentObj.transform;
            VehicleCornersTransList.Add(cornerObj.transform);
        }

        Debug.Log("Corners Created Successfully");
    }
    #endregion
}
