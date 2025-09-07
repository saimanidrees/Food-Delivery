using Gley.TrafficSystem;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class AirVehicle : VehicleBase
{
    [SerializeField] float goingUpDownValue = 0;

    public float GoingUpDownValue => goingUpDownValue;
    #region Overrides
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
    public override void UpdateBehaviour()
    {
        base.UpdateBehaviour();
    }

    //public override void UpdateEnginePower(float currentMotorForce)
    //{
    //    base.UpdateEnginePower(currentMotorForce);
    //}
    public override void PlayerTakingThisVehicle()
    {
        base.PlayerTakingThisVehicle();
    }
    public override void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingInVehicleCompleted, bool skipTransition = false)
    {
        base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingInVehicleCompleted, skipTransition);
    }

    public override void ExitingVehicle(Transform playerTrans, Action startExiting, Action onExitVehicle)
    {
        base.ExitingVehicle(playerTrans, startExiting, onExitVehicle);
    }

    public override void OnCollisionStay(Collision collision)
    {
        base.OnCollisionStay(collision);
    }

    public override IEnumerator StartIgnition()
    {
        return base.StartIgnition();
    }

    public override IEnumerator StopIgnition()
    {
        return base.StopIgnition();
    }

    public override void SubscribeControls()
    {
        //ControlsInputManager.Instance.onFlyUpEvent += OnFlyUpEvent;
        //ControlsInputManager.Instance.onFlyDownEvent += OnFlyDownEvent;
        base.SubscribeControls();
    }

    private void OnFlyUpEvent(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            goingUpDownValue = 1;
        }
        else if (context.canceled)
        {
            goingUpDownValue = 0;
        }
    }
    private void OnFlyDownEvent(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            goingUpDownValue = -1;

        }
        else if (context.canceled)
        {
            goingUpDownValue = 0;
        }
    }
    public override void UnsubscribeConstrols()
    {
        //ControlsInputManager.Instance.onFlyUpEvent -= OnFlyUpEvent;
        //ControlsInputManager.Instance.onFlyDownEvent -= OnFlyDownEvent;
        base.UnsubscribeConstrols();
    }

    public override void TakeVehicleControls(MyCharacterController _myCharacterController, CharacterRigHandler characterRigHandler)
    {
        base.TakeVehicleControls(_myCharacterController, characterRigHandler);
        //CameraSwitcher.Instance.SwitchToAirVehicleCamera(ThirdPersonCameraPosTrans);
        //GameplayUIManager.Instance.SetAirVehicleControls(true);
    }
    public override void ReleaseVehicleControls()
    {
        //GameplayUIManager.Instance.SetAirVehicleControls(false);
        base.ReleaseVehicleControls();
    }

    #endregion

    #region EditorScripts

    public override void AddRequiredComponentsAndSetReferences()
    {
        base.AddRequiredComponentsAndSetReferences();
    }
    [Button]
    public virtual void SetHierarchyAndSetReferences()
    {
        Transform vehicleHolderTrans = FindOrCreateNewObject("VehicleHolder", transform);
        _COM = FindOrCreateNewObject("COM", transform);
        Transform bodyTrans = FindOrCreateNewObject("Body", vehicleHolderTrans);
        Transform cameraPosTrans = FindOrCreateNewObject("ThirdPersonCameraPosTrans", bodyTrans);
        ThirdPersonCameraPosTrans = cameraPosTrans;
        Transform collidersTrans = FindOrCreateNewObject("Colliders", vehicleHolderTrans);
        Transform bodyColliderTrans = FindOrCreateNewObject("BodyCollider", collidersTrans);
        if (bodyColliderTrans.TryGetComponent(out Collider col))
        {
            BodyCollider = col;
        }
        else
        {
            BodyCollider = bodyColliderTrans.AddComponent<BoxCollider>();
        }
        EnterVehicleComponent = bodyColliderTrans.AddComponent<EnterVehicleComponent>();
        Transform brakeLightsObjTrans = FindOrCreateNewObject("BrakeLights", vehicleHolderTrans);
        BrakeLightObj = brakeLightsObjTrans.gameObject;
        Transform AudioSourcesParentTrans = FindOrCreateNewObject("AudioFiles", transform);
        SetCornersForPath(vehicleHolderTrans);
    }
    Transform FindOrCreateNewObject(string str, Transform parentTrans)
    {
        Transform trans = parentTrans.Find(str);

        if (trans == null)
        {
            GameObject obj = new(str);
            obj.transform.SetParent(parentTrans);
            trans = obj.transform;
            trans.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        return trans;
    }
    public void SetCornersForPath(Transform vehicleHolderTrans)
    {
        Transform cornersForPathParentTrans = FindOrCreateNewObject("CornersForPath", vehicleHolderTrans);
        DestroyImmediate(cornersForPathParentTrans.gameObject);
        cornersForPathParentTrans = FindOrCreateNewObject("CornersForPath", vehicleHolderTrans);

        VehicleCornersTransList.Clear();

        Collider col = BodyCollider;
        Bounds bounds = col.bounds;
        Vector3 size = bounds.extents;

        // Define local-space offsets
        Vector3[] localOffsets = new Vector3[5];

        // Corners in local space
        localOffsets[0] = new Vector3(-size.x - 0.5f, -size.y, -size.z - 0.5f);
        localOffsets[1] = new Vector3(size.x + 0.5f, -size.y, -size.z - 0.5f);
        localOffsets[2] = new Vector3(size.x + 0.5f, -size.y, 0.5f);
        localOffsets[3] = new Vector3(-size.x - 0.5f, -size.y, 0.5f);
        localOffsets[4] = new Vector3(-size.x - 0.5f, -size.y, 0);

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
            cornerObj.transform.parent = cornersForPathParentTrans.transform;
            VehicleCornersTransList.Add(cornerObj.transform);
        }

        Debug.Log("Corners Created Successfully");

    }

    #endregion

}
