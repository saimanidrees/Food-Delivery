using Cinemachine;
using DG.Tweening;
using MTAssets.EasyMinimapSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class MyCharacterController : MonoBehaviour, IDamagableInterface
{
    [Header("<=====ScriptableObjects===========>")]
    [SerializeField] HeroStats heroStats = null;

    [Header("<============CharacterControllersType=============>")]
    [SerializeField] PlayerBehaviourBase thirdPersonHandler = null;
    [SerializeField] PlayerBehaviourBase firstPersonHandler = null;

    [Header("<============References=============>")]
    public CharacterController characterController = null;
    public CharacterAnimationHandler characterAnimationHandler = null;
    [SerializeField] MinimapItem minimapItem = null;
    [SerializeField] MinimapCamera minimapCamera = null;
    [SerializeField] EnterVehicleHandler enterVehicleHandler = null;
    [SerializeField] CharacterRigHandler characterRigHandler = null;
    [SerializeField] GameObject playerMeshObj = null;

    [Header("<============GroundCheck=============>")]
    public LayerMask groundLayerToDetect;
    public Vector3 groundPositionOffset = Vector3.zero;
    public float sphereRadius = 1;

    [Header("<============Varaible=============>")]
    public float gravity = -9.81f;

    [Header("<============Debug/Testing=============>")]
    public Camera mainCamera = null;
    public float gravityOffsetValue = 0;
    [SerializeField] bool isGrounded = false;
    public float currentMovementSpeed = 0;
    public Vector2 cameraRotationSmoothValue = Vector2.zero;
    public Transform weaponAimTargetTrans = null;
    [SerializeField] bool stopMovement = false;
    [SerializeField] bool stopRotation = false;
    [SerializeField] bool overrideUserInput = false;
    [SerializeField] bool isDead = false;
    [SerializeField] bool handleGravity = true;
    [SerializeField] bool isSprinting = false;
    [SerializeField] bool flyBtnPressed = false;
    [SerializeField] bool isPlayerActive = false;
    [SerializeField] Vector2 moveInput = Vector2.zero;
    [SerializeField] Action onCloseCurrentBehaviour = null;
    [SerializeField] float groundYPos = 0;
    [SerializeField] PlayerBehaviourBase currentPlayerBehaviourBase = null;
    Tween currentTween;
    public static MyCharacterController Instance = null;

    #region <===============Setters/Getters=======================>
    public bool _StopMovement
    {
        get
        {
            return stopMovement;
        }
        set
        {
            stopMovement = value;
        }
    }
    public bool _StopRotation
    {
        get
        {
            return stopRotation;
        }
        set
        {
            stopRotation = value;
        }
    }
    public bool _HandleGravity
    {
        get
        {
            return handleGravity;
        }
        set
        {
            handleGravity = value;
        }
    }
    public bool IsSprinting
    {
        get { return isSprinting; }
        set { isSprinting = value; }
    }
    public float SetupPlayerMaxHealth
    {
        set {/* GameplayUIManager.Instance.playerHealthHandler.SetUpHealth(value);*/ }
    }
    public float CurrentPlayerHealth
    {
        get => 0;
        //get { return GameplayUIManager.Instance.playerHealthHandler.currentHealth; }
        //set { GameplayUIManager.Instance.playerHealthHandler.UpdateHealth(value); }
    }
    public CharacterRigHandler CharacterRigHandler => characterRigHandler;
    public CinemachineFreeLook _CinemachineFreeLook => CameraSwitcher.Instance.ThirPersonCamera;
    public CinemachineCameraOffset _CinemachineCameraOffset => CameraSwitcher.Instance.thirdPersonCameraOffet;
    public MultiAimConstraint _SpineMultiAimConstraint => CharacterRigHandler.SpineMultiAimConstraint;
    public bool _IsDead => isDead;
    public bool OverrideUserInput => overrideUserInput;
    public PlayerBehaviourBase _ThirdPersonBehaviour => thirdPersonHandler;
    public PlayerBehaviourBase _FirstPersonBehaviour => firstPersonHandler;
    public HeroStats _HeroStats => heroStats;
    public int RemotePowerUpsValue => SaveSystem.RemotePowerUpsValue;
    public bool IsGrounded
    {
        get { return isGrounded; }
        set { isGrounded = value; }
    }
    public float GroundYPos { get { return groundYPos; } set { groundYPos = value; } }
    public bool IsPlayerActive => isPlayerActive;
    public Action OnCloseCurrentBehaviour
    {
        get { return onCloseCurrentBehaviour; }
        set { onCloseCurrentBehaviour = value; }
    }
    public Vector2 _MoveInput
    {
        get
        {
            if (!overrideUserInput)
            {
                moveInput = ControlsInputManager.Instance ? ControlsInputManager.Instance._MoveInput : Vector2.zero;
            }

            return moveInput;
        }
    }

    #endregion <===============Setters/Getters=======================/>


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void FixedUpdate()
    {
        if (currentPlayerBehaviourBase)
        {
            currentPlayerBehaviourBase.CustomFixedUpdate();
        }
    }
    public IEnumerator Initialize()
    {
        mainCamera = CameraSwitcher.Instance.mainCamera;
        weaponAimTargetTrans = CameraSwitcher.Instance.GetTarget();
        SetupPlayerMaxHealth = _HeroStats.maxHealth;
        EnterExitVehicleManager.Instance.OnEnterVehicleEvent += OnEnterVehicle;
        EnterExitVehicleManager.Instance.OnExitVehicleEvent += OnExitVehicle;

        SetMainPlayerControls();

        yield return null;
    }
    public void OnEnterVehicle(EnterVehicleComponent enterVehicleComponent)
    {
        enterVehicleComponent.vehicleBase.PlayerTakingThisVehicle();
        StartCoroutine(GettingInVehicleTransition(enterVehicleComponent.vehicleBase));
    }
    IEnumerator GettingInVehicleTransition(VehicleBase vehicleBase)
    {
        enterVehicleHandler.enabled = false;
        overrideUserInput = true;
        GameplayUIManager.Instance.SetCharacterControls(false);

        //GetPathToDoor
        //Transform closestCornerTrans = null;
        //float closestPoint = Mathf.Infinity;
        //for (int j = 0; j < groundVehicleBase.VehicleCornersTransList.Count; j++)
        //{
        //    Transform currentCornerPosTrans = groundVehicleBase.VehicleCornersTransList[j];
        //    float distance = Vector3.Distance(transform.position, currentCornerPosTrans.position);
        //    if (distance < closestPoint)
        //    {
        //        closestPoint = distance;
        //        closestCornerTrans = groundVehicleBase.VehicleCornersTransList[j];
        //    }
        //}
        //List<Transform> pathToDoorTransList = UpdatePathToDoorList(groundVehicleBase.VehicleCornersTransList.IndexOf(closestCornerTrans), groundVehicleBase.VehicleCornersTransList.Count - 1, groundVehicleBase.VehicleCornersTransList);

        //MyCustomLogs.DrawLine(transform.position, pathToDoorTransList[0].position, Color.yellow, 3);

        //for (int i = 0; i < pathToDoorTransList.Count - 1; i++)
        //{
        //    MyCustomLogs.DrawLine(pathToDoorTransList[i].position, pathToDoorTransList[i + 1].position, Color.yellow, 3);
        //}
        //MoveTowardsVehicle

        MyCustomLogs.Write("MoveTowardsVehicle");
        bool skipTransition = true;

        //foreach (var cornerTrans in pathToDoorTransList)
        //{
        //    float cancelWaitDuration = 3f;
        //    float currentTime = 0f;

        //    while (currentTime < cancelWaitDuration)
        //    {
        //        Vector3 targetPos = cornerTrans.position;
        //        targetPos.y = transform.position.y;
        //        float dist = Vector3.Distance(transform.position, targetPos);
        //        if (dist <= 0.5f)
        //            break;

        //        Vector3 dir = targetPos - transform.position;
        //        dir.y = 0;
        //        dir.Normalize();
        //        characterController.Move(currentMovementSpeed * Time.deltaTime * dir);
        //        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 500 * Time.deltaTime);
        //        characterAnimationHandler.SetMovementAnimation(dir);
        //        skipTransition = currentTime >= cancelWaitDuration;
        //        currentTime += Time.deltaTime;
        //        yield return null; // Let Unity breathe
        //    }

        //    // Stop moving for this corner
        //}


        MyCustomLogs.Write("ReachedAtGate");

        characterAnimationHandler.SetMovementAnimation(Vector2.zero);
        RemoveMainPlayerControls();

        Vector3 doorDir = vehicleBase.VehicleSeatInfoBase.VehicleSeatPosTrans.position - transform.position;
        doorDir.y = 0;
        doorDir.Normalize();
        transform.DORotateQuaternion(Quaternion.LookRotation(doorDir, Vector3.up), 0.25f).OnComplete(() =>
        {
            vehicleBase.EnteringVehicle(transform,
            () => //StartEntering
            {
                characterAnimationHandler.SetVehicleEnterExitState(true, 1, (int)vehicleBase.VehicleType);
            },
            () => //onSittingComplete
            {
                transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                vehicleBase.TakeVehicleControls(this, characterRigHandler);
                overrideUserInput = false;
            }, skipTransition);
        });



        yield return null;
    }
    List<Transform> UpdatePathToDoorList(int startingIndex, int destIndex, List<Transform> oneWayPathToDoor)
    {
        List<Transform> pathToDoor = new();

        int count = oneWayPathToDoor.Count;
        if (count == 0 || startingIndex < 0 || destIndex < 0 || startingIndex >= count || destIndex >= count)
            return pathToDoor;

        int diff = (destIndex - startingIndex + count) % count;
        bool checkClockwise = diff <= count / 2;

        int index = startingIndex;
        int counter = 0;

        while (counter < count)
        {
            pathToDoor.Add(oneWayPathToDoor[index]); // Add current point

            if (index == destIndex) // If reached destination, stop
                break;

            index = checkClockwise
                ? (index + 1) % count
                : (index - 1 + count) % count;

            counter++;
        }

        return pathToDoor;
    }


    public void OnExitVehicle(EnterVehicleComponent enterVehicleComponent)
    {

        VehicleBase vehicleBase = enterVehicleComponent.vehicleBase;

        if (vehicleBase.CurrentSpeed > 2)
        {
            Debug.Log("CurrentSpeed = " + vehicleBase.CurrentSpeed + "Hence, Speed Should be Less than 2 to Exit Vehicle");

            return;
        }

        overrideUserInput = true;
        vehicleBase.ExitingVehicle(transform,
            () =>//OnOpenGateCompleted
            {
                characterAnimationHandler.SetVehicleEnterExitState(false, 1, (int)vehicleBase.VehicleType);
            },
            () =>//OnExitingCompleted
            {
                transform.parent = GameplayManager.Instance.SpawnPosTrans;
                SetMainPlayerControls();
                //GameplayUIManager.Instance.AssignCurrentWeapon();
                GameplayUIManager.Instance.SetCharacterControls(true);
                characterAnimationHandler.SetVehicleEnterExitState(false, 1, (int)vehicleBase.VehicleType);
                overrideUserInput = false;
            });

        //ExitTransitionCompleted
    }

    public void SetCameraZoom(float zoomValue)
    {
        if (currentTween != null && currentTween.IsActive())
        {
            DOTween.Kill(currentTween);
        }

        float animatedValue = _CinemachineCameraOffset.m_Offset.z;
        currentTween = DOTween.To(() => animatedValue, x => animatedValue = x, zoomValue, 0.25f)
            .OnUpdate(() =>
            {
                _CinemachineCameraOffset.m_Offset.z = animatedValue;

            })
            .OnComplete(() =>
            {
            });
    }
    public void SetCameraXOffset(float xOffset, float duration = 0.25f, Action onComplete = null)
    {
        if (currentTween != null && currentTween.IsActive())
        {
            DOTween.Kill(currentTween);
        }

        float animatedValue = _CinemachineCameraOffset.m_Offset.x;
        currentTween = DOTween.To(() => animatedValue, x => animatedValue = x, xOffset, duration)
            .OnUpdate(() =>
            {
                _CinemachineCameraOffset.m_Offset.x = animatedValue;

            })
            .OnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }
    public void SetSlowMoEffect(float targetSlowMoTime, float duration = 0.25f, float delay = 0, Action onComplete = null)
    {
        if (currentTween != null && currentTween.IsActive())
        {
            DOTween.Kill(currentTween);
        }

        float animatedValue = Time.timeScale;
        currentTween = DOTween.To(() => animatedValue, x => animatedValue = x, targetSlowMoTime, duration)
            .OnUpdate(() =>
            {
                Time.timeScale = animatedValue;
            })
            .SetUpdate(true)
            .SetDelay(delay)
            .OnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }
    public void TakeDamage(float damageValue, Vector3 hitPoint, NatureElementType hitElement = NatureElementType.Solid, float stunDuration = 0)
    {
        if (_IsDead)
            return;

        //MyCustomLogs.Write("Player Taking UpdateHealth");
        //characterAnimationHandler.OnTakingDamage();

        //CurrentPlayerHealth = -damageValue;

        //ParticleSystemManager.Instance.SpawnParticle(hitElement, hitPoint, Quaternion.identity);

        if (CurrentPlayerHealth <= 0)
        {
            Dead();
        }
    }
    void Dead()
    {
        onCloseCurrentBehaviour?.Invoke();
        UnSubscribeToEvents();
        //shootingSystem.enabled = false;
        thirdPersonHandler.enabled = true;
        isDead = true;
        overrideUserInput = true;
        stopMovement = true;
        stopRotation = true;
        //characterAnimationHandler.DeadTrigger();
        StartCoroutine(nameof(FallCoroutine));
        //LevelManager.Instance.LevelFailed();
    }
    IEnumerator FallCoroutine()
    {
        float currentTime = 5;
        while (currentTime >= 0)
        {
            MyCustomLogs.Write("Falling");
            characterController.Move(gravity / 2 * Time.deltaTime * Vector3.up);
            currentTime -= Time.deltaTime;
            yield return null;
        }
    }
    void SetMainPlayerControls()
    {
        MiniMapHandler.Instance.SetMiniMap(true, minimapCamera);
        MiniMapHandler.Instance.AddHighlightItem(minimapItem);
        minimapItem.enabled = true;
        minimapCamera.enabled = true;
        SubscribeToEvents();
        stopMovement = false;
        stopRotation = false;
        characterController.enabled = true;
        enterVehicleHandler.enabled = true;
        SwitchToThirdPerson();
        CameraSwitcher.Instance.SwitchToThirdPersonCamera(transform);
        isPlayerActive = true;
    }
    void RemoveMainPlayerControls()
    {
        isPlayerActive = false;
        enterVehicleHandler.enabled = false;
        characterController.enabled = false;
        if (currentPlayerBehaviourBase) currentPlayerBehaviourBase.enabled = false;
        MiniMapHandler.Instance.SetMiniMap(false, null);
        MiniMapHandler.Instance.RemoveHighItem(minimapItem);
        minimapItem.enabled = false;
        minimapCamera.enabled = false;
        UnSubscribeToEvents();
        onCloseCurrentBehaviour?.Invoke();
        onCloseCurrentBehaviour = null;
    }
    void SwitchToThirdPerson()
    {
        if (currentPlayerBehaviourBase)
        {
            currentPlayerBehaviourBase.enabled = false;
        }
        currentPlayerBehaviourBase = thirdPersonHandler;
        currentPlayerBehaviourBase.enabled = true;
    }
    void SwitchToFirstPerson()
    {
        if (currentPlayerBehaviourBase)
        {
            currentPlayerBehaviourBase.enabled = false;
        }
        currentPlayerBehaviourBase = firstPersonHandler;
        currentPlayerBehaviourBase.enabled = true;
    }
    public void SetPlayerMesh(bool state)
    {
        playerMeshObj.SetActive(state);
    }
    void SubscribeToEvents()
    {
        characterAnimationHandler.OnRootMotionPositionUpdate += OnRootMotionPositionChange;
    }
    void UnSubscribeToEvents()
    {
        characterAnimationHandler.OnRootMotionPositionUpdate -= OnRootMotionPositionChange;
    }
    public void OnRootMotionPositionChange(Vector3 deltaPos)
    {
        //Debug.Log("deltaPos = " + deltaPos);
        //if (currentPlayerBehaviourBase)
        //    currentPlayerBehaviourBase.Movement();
        if (currentPlayerBehaviourBase)
            currentPlayerBehaviourBase.RootMovement(deltaPos);
    }
}
