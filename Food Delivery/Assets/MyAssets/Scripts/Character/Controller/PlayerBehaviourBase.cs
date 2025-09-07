using Cinemachine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBehaviourBase : MonoBehaviour
{
    public bool _IsGrounded
    {
        get { return MyCharacterController.Instance.IsGrounded; }
        set { MyCharacterController.Instance.IsGrounded = value; }
    }
    public bool _StopMovement
    {
        get { return MyCharacterController.Instance._StopMovement; }
        set { MyCharacterController.Instance._StopMovement = value; }
    }
    public bool _StopRotation
    {
        get { return MyCharacterController.Instance._StopRotation; }
        set { MyCharacterController.Instance._StopRotation = value; }
    }
    public Vector3 _GroundPositionOffset
    {
        get { return MyCharacterController.Instance.groundPositionOffset; }
        set { MyCharacterController.Instance.groundPositionOffset = value; }
    }
    public float _SphereRadius
    {
        get { return MyCharacterController.Instance.sphereRadius; }
        set { MyCharacterController.Instance.sphereRadius = value; }
    }
    public float _GravityOffsetValue
    {
        get { return MyCharacterController.Instance.gravityOffsetValue; }
        set { MyCharacterController.Instance.gravityOffsetValue = value; }
    }
    public float _Gravity
    {
        get { return MyCharacterController.Instance.gravity; }
        set { MyCharacterController.Instance.gravity = value; }
    }
    public LayerMask _GroundLayerToDetect
    {
        get { return MyCharacterController.Instance.groundLayerToDetect; }
        set { MyCharacterController.Instance.groundLayerToDetect = value; }
    }
    public Vector2 _CameraRotationSmoothValue
    {
        get { return MyCharacterController.Instance.cameraRotationSmoothValue; }
        set { MyCharacterController.Instance.cameraRotationSmoothValue = value; }
    }
    public float _CurrentMovementSpeed
    {
        get
        {
            return MyCharacterController.Instance.currentMovementSpeed;
        }
        set
        {
            MyCharacterController.Instance.currentMovementSpeed = value;
        }
    }
    public CharacterAnimationHandler _CharacterAnimationHandler => MyCharacterController.Instance.characterAnimationHandler;
    public Camera _MainCamera => MyCharacterController.Instance.mainCamera;
    public Vector2 MoveInput => MyCharacterController.Instance._MoveInput;
    public Vector2 _LookInput => ControlsInputManager.Instance != null ? ControlsInputManager.Instance._LookInput : Vector2.zero;
    public CharacterController _CharacterController => MyCharacterController.Instance.characterController;
    public CinemachineFreeLook _CinemachineFreeLookCamera => MyCharacterController.Instance._CinemachineFreeLook;
    public CinemachineCameraOffset _CinemachineCameraOffset => MyCharacterController.Instance._CinemachineCameraOffset;
    //public float _JumpValue => MyCharacterController.Instance.jumpValue;
    //public PlayerParticleHolder _PlayerParticleHolder => MyCharacterController.Instance.playerParticleHolder;
    public bool _IsDead => MyCharacterController.Instance._IsDead;
    public bool IsPlayerActive => MyCharacterController.Instance.IsPlayerActive;
    float GroundYPos { get { return MyCharacterController.Instance.GroundYPos; } set { MyCharacterController.Instance.GroundYPos = value; } }

    [Header("<=======Values======>")]
    public float playerRotationSpeed = 500;
    public float playerMovementSpeed = 1;

    [SerializeField] private float maxTiltAngle = 15f;
    [SerializeField] private float tiltSmoothTime = 0.1f;
    [SerializeField] private float tiltRate = 0.2f;

    public float cameraHorizontalRotationSpeed = 2;
    public float cameraVerticalRotationSpeed = 0.05f;
    public float cameraRotationSmoothValue = 1;
    [SerializeField] bool isInitialze = false;

    [Header("<=======Debug/Testing======>")]
    private float currentTilt = 0f;
    private float tiltVelocity = 0f;


    public virtual void OnEnable()
    {

    }
    public virtual void OnDisable()
    {

    }
    private void Start()
    {
        isInitialze = true;
    }
    public void CustomFixedUpdate()
    {
        if (!isInitialze || !IsPlayerActive)
            return;

        DetectGround();
        HandlerGravity();
        //Movement();
        UpdateMovmementAnimation();
        Rotation();
        CameraRotation();
    }
    public virtual void UpdateMovmementAnimation()
    {
        CharacterAnimationHandler.Instance.SetMovementAnimation(MoveInput);
    }
    void DetectGround()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, _GroundPositionOffset.y, _GroundLayerToDetect))
        {
            GroundYPos = hitInfo.collider.transform.position.y;
            _IsGrounded = true;
        }
        else
        {
            _IsGrounded = false;
        }
        _IsGrounded = Physics.CheckSphere(transform.position + _GroundPositionOffset, _SphereRadius, _GroundLayerToDetect);
    }
    public virtual void HandlerGravity()
    {
        if (!MyCharacterController.Instance._HandleGravity)
            return;

        _GravityOffsetValue += _Gravity * Time.deltaTime;
        _GravityOffsetValue = _GravityOffsetValue < -2 ? -2 : _GravityOffsetValue;

        if (_IsGrounded)
        {
            _GravityOffsetValue = -2;
        }
        else
        {

        }
    }
    public virtual void RootMovement(Vector3 deltaPos)
    {

    }
    public virtual void Movement()
    {

    }
    public virtual void Rotation()
    {

    }
    public virtual void RotationToTarget(Vector3 targetDir)
    {
        if (targetDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDir, Vector3.up);

            float targetTilt = 0f;

            //if (_IsSprinting)
            //{
            //    float signedAngle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);

            //    // Optional: Increase responsiveness by scaling the angle
            //    float responsiveAngle = signedAngle * (_CurrentMovementSpeed * tiltRate); // Increase factor if needed

            //    targetTilt = -Mathf.Clamp(responsiveAngle / 45f, -1f, 1f) * maxTiltAngle;
            //}

            // Faster tilt response while sprinting
            float smoothTime =/* _IsSprinting ? tiltSmoothTime * 0.5f :*/ tiltSmoothTime;

            currentTilt = Mathf.SmoothDamp(currentTilt, targetTilt, ref tiltVelocity, smoothTime);

            Quaternion tiltRotation = Quaternion.Euler(0f, 0f, currentTilt);
            Quaternion finalRotation = targetRotation * tiltRotation;

            transform.rotation = Quaternion.RotateTowards(transform.rotation, finalRotation, playerRotationSpeed * Time.unscaledDeltaTime);
        }
        else
        {
            currentTilt = Mathf.SmoothDamp(currentTilt, 0f, ref tiltVelocity, tiltSmoothTime);

            Quaternion noTilt = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Quaternion.Euler(0f, 0f, currentTilt);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, noTilt, playerRotationSpeed * Time.unscaledDeltaTime);
        }
    }
    public virtual void CameraRotation()
    {
        _CameraRotationSmoothValue = _LookInput;
        _CinemachineFreeLookCamera.m_XAxis.m_InputAxisValue = _CameraRotationSmoothValue.x * cameraHorizontalRotationSpeed;
        _CinemachineFreeLookCamera.m_YAxis.m_InputAxisValue = -_CameraRotationSmoothValue.y * cameraVerticalRotationSpeed;
    }
    //private void OnDrawGizmos()
    //{
    //    if (MyCharacterController.Instance)
    //    {
    //        Gizmos.color = Color.red;
    //        Gizmos.DrawSphere(transform.position + _GroundPositionOffset, _SphereRadius);
    //    }
    //}
}
