using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class CharacterAnimationHandler : MonoBehaviour
{
    [Header("<============References============>")]
    [SerializeField] Animator animator = null;

    [Header("<============AnimationParameters============>")]
    [SerializeField] string movmenetMagnitudeAnimation = "MovementMagnitude";
    [SerializeField] string movementHorizontalAnimation = "Horizontal";
    [SerializeField] string movmenetVerticalAnimation = "Vertical";
    [SerializeField] string isGroundedAnimation = "IsGrounded";

    [SerializeField] string vehicleTypeIndexAnimation = "VehicleTypeIndex";
    [SerializeField] string onEnterExitVehicleAnimation = "OnEnterExitVehicle";

    [Header("<============AnimationLayers============>")]
    [SerializeField] int thirdPersonLayer = 0;
    [SerializeField] int firstPersonLayerIndex = 1;

    [Header("<============Variables============>")]
    [SerializeField] float animationTransitionSpeed = 10;

    [Header("<============Events============>")]
    Action<Vector3> onRootMotionPositionUpdate;

    [Header("<============Debug/Testing============>")]
    [SerializeField] float animationCompleteTime = 0;

    Coroutine coroutine = null;
    public static CharacterAnimationHandler Instance = null;

    Vector2 _MoveInput => MyCharacterController.Instance._MoveInput;
    bool _IsSprinting => MyCharacterController.Instance.IsSprinting;
    bool _IsGrounded => MyCharacterController.Instance.IsGrounded;
    Camera _MainCamera => MyCharacterController.Instance.mainCamera;
    bool OverrideUserInput => MyCharacterController.Instance.OverrideUserInput;
    public Action<Vector3> OnRootMotionPositionUpdate { get => onRootMotionPositionUpdate; set => onRootMotionPositionUpdate = value; }
    bool _StopMovement
    {
        get
        {
            return MyCharacterController.Instance._StopMovement;
        }
        set
        {
            MyCharacterController.Instance._StopMovement = value;
        }
    }
    bool _StopRotation
    {
        get
        {
            return MyCharacterController.Instance._StopRotation;
        }
        set
        {
            MyCharacterController.Instance._StopRotation = value;
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void LateUpdate()
    {
        if (OverrideUserInput) return;

        //SetMovementAnimation(_MoveInput);
        animator.SetBool(isGroundedAnimation, _IsGrounded);
    }
    public void SetMovementAnimation(Vector2 moveInput)
    {
        //animator.SetFloat(movmenetMagnitudeAnimation, _IsSprinting ? 2 : (moveInput.magnitude > 0 ? 1 : 0), 1, Time.deltaTime * animationTransitionSpeed);
        animator.SetFloat(movmenetMagnitudeAnimation, moveInput.magnitude, 1, Time.fixedDeltaTime * animationTransitionSpeed);
        animator.SetFloat(movementHorizontalAnimation, _IsSprinting ? 0 : moveInput.x, 1, Time.deltaTime * animationTransitionSpeed);
        animator.SetFloat(movmenetVerticalAnimation, _IsSprinting ? 2 : moveInput.y, 1, Time.deltaTime * animationTransitionSpeed);
    }
    public void SetVehicleEnterExitState(bool state, float layerWeightValue, int vehicleType)
    {
        animator.SetInteger(vehicleTypeIndexAnimation, state ? vehicleType : 0);
    }

    public void Jump()
    {

    }

    public void StartSprint()
    {

    }
    public void StopSprint()
    {

    }

    public void LeftFoot()
    {
        Debug.Log("LeftFoot");
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.leftFootSFX);
    }
    public void RightFoot()
    {
        Debug.Log("RightFoot");
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.rightFootSFX);
    }
    private void OnAnimatorMove()
    {
        Vector3 deltaPos = animator.deltaPosition;
        onRootMotionPositionUpdate?.Invoke(deltaPos);
    }
}
