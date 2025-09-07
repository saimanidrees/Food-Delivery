using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Windows;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using System;
using System.Drawing;
using Unity.VisualScripting;
using Lean.Touch;
using static CW.Common.CwInputManager;

[System.Serializable]
public class Vector2UnityEvent : UnityEvent<Vector2> { }
public class ControlsInputManager : MonoBehaviour
{
    [Header("<=============References==============>")]
    [SerializeField] PlayerInput playerInput = null;

    //[Header("<=============Events==============>")]
    //[SerializeField] float swipeThreshold = 0.1f;

    [Header("<=============Events==============>")]

    public Action<InputAction.CallbackContext> onMoveEvent = null;

    //public Action<InputAction.CallbackContext> onAimEvent = null;
    //public Action<InputAction.CallbackContext> onRapidFireEvent = null;
    //public Action<InputAction.CallbackContext> onJumpEvent = null;
    //public Action<InputAction.CallbackContext> onSprintEvent = null;
    //public Action<InputAction.CallbackContext> onPunchEvent = null;
    //public Action<InputAction.CallbackContext> onKickEvent = null;
    //public Action<InputAction.CallbackContext> onFlyEvent = null;
    //public Action<InputAction.CallbackContext> onLandEvent = null;
    //public Action<InputAction.CallbackContext> onLaserEvent = null;
    //public Action<InputAction.CallbackContext> onAirRapidFireEvent = null;
    //public Action<InputAction.CallbackContext> onAirSpecialAttackEvent = null;
    //public Action<InputAction.CallbackContext> onFlyUpEvent = null;
    //public Action<InputAction.CallbackContext> onFlyDownEvent = null;
    //public Action<InputAction.CallbackContext> onCastSpell1 = null;
    //public Action<InputAction.CallbackContext> onCastSpell2 = null;
    //public Action<InputAction.CallbackContext> onCastSpell3 = null;
    //public Action<InputAction.CallbackContext> onPetAttack = null;

    public Action<InputAction.CallbackContext> onEnterVehicle = null;
    public Action<InputAction.CallbackContext> onExitVehicle = null;


    public Action<InputAction.CallbackContext> onWheelie = null;
    public Action<InputAction.CallbackContext> onBrake = null;
    public Action<InputAction.CallbackContext> onNos = null;
    public Action<InputAction.CallbackContext> onCameraSwitch = null;



    [Header("<=============Debug/Testing==============>")]
    [SerializeField] Vector2 moveInput = Vector2.zero;
    [SerializeField] Vector2 lookInput = Vector2.zero;
    //[SerializeField] bool isSprinting = false;
    [SerializeField] float swipeDetectedFingerID = -1;
    List<LeanFinger> notTouchingUIFingersList = new();
    [SerializeField] bool isDetectingScreenTouch = false;
    public static ControlsInputManager Instance = null;

    public Vector2 _MoveInput => moveInput;
    public Vector2 _LookInput => lookInput;
    //public bool _IsSprinting => isSprinting;

    private void Start()
    {
        LeanTouch.OnGesture += SwipeDetected;
    }
    void PlayerMovement(InputAction.CallbackContext ctx)
    {
        onMoveEvent?.Invoke(ctx);
        moveInput = ctx.ReadValue<Vector2>();
    }
    void EnterVehicle(InputAction.CallbackContext ctx)
    {
        onEnterVehicle?.Invoke(ctx);
    }
    void ExitVehicle(InputAction.CallbackContext ctx)
    {
        onExitVehicle?.Invoke(ctx);
    }
    void Brake(InputAction.CallbackContext ctx)
    {
        onBrake?.Invoke(ctx);
    }
    void Nos(InputAction.CallbackContext ctx)
    {
        onNos?.Invoke(ctx);
    }
    void Wheelie(InputAction.CallbackContext ctx)
    {
        onWheelie?.Invoke(ctx);
    }
    void CameraSwitch(InputAction.CallbackContext ctx)
    {
        onCameraSwitch?.Invoke(ctx);
    }

    private void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.parent = null;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        EnhancedTouchSupport.Enable();
        playerInput.actions.FindAction("Movement").performed += PlayerMovement;

        playerInput.actions.FindAction("EnterVehicle").started += EnterVehicle;
        playerInput.actions.FindAction("ExitVehicle").started += ExitVehicle;

        playerInput.actions.FindAction("Brake").started += Brake;
        playerInput.actions.FindAction("Brake").canceled += Brake;

        playerInput.actions.FindAction("Nos").started += Nos;
        playerInput.actions.FindAction("Nos").canceled += Nos;

        playerInput.actions.FindAction("Wheelie").started += Wheelie;
        playerInput.actions.FindAction("Wheelie").canceled += Wheelie;

        playerInput.actions.FindAction("CameraSwitch").started += CameraSwitch;
        playerInput.actions.FindAction("CameraSwitch").canceled += CameraSwitch;
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        playerInput.actions.FindAction("HandleMovement").performed -= PlayerMovement;

        playerInput.actions.FindAction("EnterVehicle").started -= EnterVehicle;
        playerInput.actions.FindAction("ExitVehicle").started -= ExitVehicle;

        playerInput.actions.FindAction("Brake").started -= Brake;
        playerInput.actions.FindAction("Brake").canceled -= Brake;

        playerInput.actions.FindAction("Nos").started -= Nos;
        playerInput.actions.FindAction("Nos").canceled -= Nos;

        playerInput.actions.FindAction("Wheelie").started -= Wheelie;
        playerInput.actions.FindAction("Wheelie").canceled -= Wheelie;
    }
    private void Update()
    {
        if (LeanTouch.Fingers.Count <= 0)
        {
            lookInput = Vector2.zero;
        }
    }
    public void SwipeDetected(List<LeanFinger> leanFingerList)
    {
        foreach (var finger in leanFingerList)
        {
            if (!finger.StartedOverGui)
            {
                notTouchingUIFingersList.Add(finger);
            }
        }

        if (notTouchingUIFingersList.Count > 0)
        {
            lookInput = LeanGesture.GetScreenDelta(notTouchingUIFingersList);
        }
        else
        {
            lookInput = Vector2.zero;
        }
        //MyCustomLogs.Write("SwipeDetected() => LookInput = " + lookInput);

        notTouchingUIFingersList.Clear();
    }
}
