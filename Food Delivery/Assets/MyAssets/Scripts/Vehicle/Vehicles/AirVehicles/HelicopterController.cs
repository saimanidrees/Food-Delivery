using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelicopterController : AirVehicle
{
    [Space(1)]
    [Header("<=========Helicopter========>")]
    [Header("Wings")]
    [SerializeField] Transform wingsTrans = null;
    [SerializeField] float wingsRotationPower = 2;
    [SerializeField] float wingsMaxRotationPower = 20;

    [Header("DoorRefs")]
    [SerializeField] Transform windParticleTrans = null;
    [SerializeField] float windParticleShowDistance = 10;

    [Header("DoorRefs")]
    [SerializeField] Transform doorTrans = null;
    [SerializeField] float openDoorAngle = 50;

    [Header("HandleMovement Settings")]
    [SerializeField] float liftForceRatio = 0.3f;
    [SerializeField] float moveForceRatio = 0.3f;

    [Header("Tilt Settings")]
    [SerializeField] float tiltAngle = 30f;           // Max tilt angle
    [SerializeField] float tiltSmoothness = 3f;       // How smoothly it tilts
    [SerializeField] float yawSpeed = 100f;           // Yaw rotation speed
    [SerializeField] float maxTiltAngle = 30f; // Tilt clamping
    [SerializeField] float hoverSmoothValue = 1;
    [SerializeField] private float hoverStabilizationForce = 2.5f; // You can tweak this in Inspector

    [Header("Debug/Testing")]
    [SerializeField] float currentYaw = 0f;
    [SerializeField] float currentWingRotationSpeed = 0;

    //[SerializeField] Vector3 velocity;

    [SerializeField] float currentEnginePower = 0;

    float CurrentEnginePower => currentEnginePower;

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
        UpdateWings();
        HandleMovement();
        HandleTilt();
        HandleYaw();
        HandleAutoHover();

        base.UpdateBehaviour();
    }
    void UpdateWings()
    {
        currentWingRotationSpeed += wingsRotationPower * Time.deltaTime;
        currentWingRotationSpeed = Math.Clamp(currentWingRotationSpeed, 0, wingsMaxRotationPower);
        wingsTrans.Rotate(Vector3.up * currentWingRotationSpeed);
    }

    #region OverrideRegion

    public override void EnteringVehicle(Transform playerTrans, Action onStartEnteringVehicle, Action onSittingComplete, bool skipTransition = false)
    {
        if (skipTransition)
        {
            onStartEnteringVehicle?.Invoke();
            onStartEnteringVehicle = null;
            base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingComplete);
        }
        else
        {
            onStartEnteringVehicle?.Invoke();
            onStartEnteringVehicle = null;
            OpenDoor(() =>
            {
                playerTrans.SetParent(VehicleSeatInfoBase.VehicleSeatPosTrans);
                playerTrans.DOLocalRotate(Vector3.zero, 0.5f);
                playerTrans.DOLocalMove(Vector3.zero, 1).
                //SetDelay(0.5f).
                OnComplete(() =>
                {
                    CloseDoor(() =>
                    {
                        base.EnteringVehicle(playerTrans, onStartEnteringVehicle, onSittingComplete);
                    });
                });
            });
        }
    }
    public override void ExitingVehicle(Transform playerTrans, Action onStartExitingVehicle, Action onExitVehicleCompleted)
    {
        ReleaseVehicleControls();
        OpenDoor(() =>
        {
            onStartExitingVehicle.Invoke();
            onStartExitingVehicle = null;
            Vector3 gettingOutPos = VehicleCornersTransList[^1].position;
            playerTrans.DORotateQuaternion(transform.rotation, 1);
            playerTrans.DOMove(gettingOutPos, 1).OnComplete(() =>
            {
                CloseDoor(null);
                base.ExitingVehicle(playerTrans, onStartExitingVehicle, onExitVehicleCompleted);
            });
        });
    }

    public override void OnCollisionStay(Collision collision)
    {
        base.OnCollisionStay(collision);
    }

    public override IEnumerator StartIgnition()
    {
        StartCoroutine(UpdateWindCoroutine());
        return base.StartIgnition();
    }
    IEnumerator UpdateWindCoroutine()
    {
        while (IsControlledByPlayer)
        {
            if (DistanceFromGround < windParticleShowDistance)
            {
                Vector3 currentPos = windParticleTrans.position;
                windParticleTrans.position = new(currentPos.x, GroundYPos, currentPos.z);
                if (!windParticleTrans.gameObject.activeInHierarchy)
                {
                    windParticleTrans.gameObject.SetActive(true);
                }
                windParticleTrans.rotation = Quaternion.LookRotation(transform.forward, Vector3.up);
            }
            else
            {
                if (windParticleTrans.gameObject.activeInHierarchy)
                {
                    windParticleTrans.gameObject.SetActive(false);
                }
            }

            yield return new WaitForSeconds(0.01f);
            Debug.Log("WingdParticlesUpdateing");
        }
        if (windParticleTrans.gameObject.activeInHierarchy)
        {
            windParticleTrans.gameObject.SetActive(false);
        }
    }

    public override IEnumerator StopIgnition()
    {
        return base.StopIgnition();
    }

    public override void SubscribeControls()
    {
        base.SubscribeControls();
    }
    public override void UnsubscribeConstrols()
    {
        base.UnsubscribeConstrols();
    }
    //public override void UpdateEnginePower(float currentMotorForce)
    //{
    //    currentEnginePower = currentMotorForce;
    //    base.UpdateEnginePower(currentMotorForce);
    //}
    public override void TakeVehicleControls(MyCharacterController _myCharacterController, CharacterRigHandler characterRigHandler)
    {
        base.TakeVehicleControls(_myCharacterController, characterRigHandler);
    }
    public override void ReleaseVehicleControls()
    {
        base.ReleaseVehicleControls();
    }
    public void OpenDoor(Action onDoorOpened)
    {
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.doorOpenSFX);
        doorTrans.DOLocalRotate(Vector3.up * openDoorAngle, 0.5f).OnComplete(() =>
        {
            onDoorOpened?.Invoke();
        });
    }
    public void CloseDoor(Action onCloseDoor)
    {
        SoundManager.Instance?.PlayAudioSource(SoundManager.Instance.doorCloseSFX);
        doorTrans.DOLocalRotate(Vector3.zero, 0.25f).OnComplete(() =>
        {
            onCloseDoor?.Invoke();
        });
    }
    #endregion


    #region Controls

    void HandleMovement()
    {
        if (RB == null) return;

        float liftInput = GoingUpDownValue;
        Vector3 finalForce = Vector3.zero;

        // --- Use local pitch & roll ---
        float pitch = transform.localEulerAngles.x;
        float roll = transform.localEulerAngles.z;

        if (pitch > 180f) pitch -= 360f;
        if (roll > 180f) roll -= 360f;

        float forwardAmount = Mathf.Clamp(pitch / maxTiltAngle, -1f, 1f);
        float rightAmount = Mathf.Clamp(-roll / maxTiltAngle, -1f, 1f);

        Vector3 moveDir = transform.forward * forwardAmount + transform.right * rightAmount;
        moveDir.y = 0;
        moveDir.Normalize();

        // Use joystick input as gate for force
        Vector2 input = new Vector2(HorizontalInput, VerticalInput);

        if (input.sqrMagnitude > 0.01f)
        {
            // Apply movement force only if user is tilting via joystick
            Vector3 horizontalForce = CurrentEnginePower * moveForceRatio * moveDir;
            finalForce += horizontalForce;
        }
        else
        {
            // Aggressively damp horizontal motion if no input
            Vector3 horizVel = new(RB.velocity.x, 0, RB.velocity.z);
            Vector3 dampened = Vector3.Lerp(horizVel, Vector3.zero, Time.deltaTime * hoverSmoothValue * 5f);
            RB.velocity = new Vector3(dampened.x, RB.velocity.y, dampened.z);
        }

        // --- Vertical Lift Force ---
        float gravityCompensation = RB.mass * Physics.gravity.magnitude;
        float verticalLift = liftInput * liftForceRatio * CurrentEnginePower;

        finalForce += Vector3.up * (gravityCompensation + verticalLift);

        // Vertical stabilization when no input
        if (Mathf.Abs(liftInput) < 0.01f)
        {
            float dampenedY = Mathf.Lerp(RB.velocity.y, 0f, Time.deltaTime * hoverSmoothValue * 5f);
            RB.velocity = new Vector3(RB.velocity.x, dampenedY, RB.velocity.z);
        }

        RB.AddForce(finalForce, ForceMode.Force);
    }



    void HandleTilt()
    {
        if (RB == null) return;

        float targetPitch = Mathf.Clamp(VerticalInput * tiltAngle, -maxTiltAngle, maxTiltAngle);
        float targetRoll = Mathf.Clamp(-HorizontalInput * tiltAngle, -maxTiltAngle, maxTiltAngle);
        float currentYaw = transform.eulerAngles.y;

        Quaternion targetRotation = Quaternion.Euler(targetPitch, currentYaw, targetRoll);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * tiltSmoothness);
    }

    void HandleYaw()
    {
        if (RB == null) return;

        currentYaw += HorizontalInput * yawSpeed * Time.deltaTime;
        Quaternion targetYaw = Quaternion.Euler(transform.eulerAngles.x, currentYaw, transform.eulerAngles.z);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetYaw, Time.deltaTime * tiltSmoothness);
    }

    void HandleAutoHover()
    {
        if (RB == null) return;

        Vector2 moveInput = new Vector2(HorizontalInput, VerticalInput);
        if (moveInput.magnitude < 0.1f)
        {
            Quaternion uprightRotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation, uprightRotation, Time.deltaTime * tiltSmoothness);
        }
    }


    #endregion



    #region EditorScripts
    public override void AddRequiredComponentsAndSetReferences()
    {
        base.AddRequiredComponentsAndSetReferences();
    }
    #endregion
}
